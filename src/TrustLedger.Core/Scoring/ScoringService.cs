using TrustLedger.Core.Entities;
using TrustLedger.Core.Enums;

namespace TrustLedger.Core.Scoring;

public class ScoringService
{
    public ScoreEvent? ForDocumentVerified(ComplianceDocument doc, IEnumerable<ScoreEvent> existingEvents)
    {
        var ruleCode = $"DOC_VERIFIED_{doc.Type}".ToUpperInvariant();

        // Never award the same document twice
        if (existingEvents.Any(e => e.SourceId == doc.Id && e.RuleCode == ruleCode))
            return null;

        if (!ScoringRules.DocumentPoints.TryGetValue(doc.Type, out var points))
            return null;

        return new ScoreEvent
        {
            BusinessId = doc.BusinessId,
            RuleCode = ruleCode,
            Points = points,
            Reason = $"{Describe(doc.Type)} verified",
            SourceId = doc.Id
        };
    }

    public ScoreEvent? ForDocumentExpired(ComplianceDocument doc, IEnumerable<ScoreEvent> existingEvents)
    {
        var ruleCode = $"DOC_EXPIRED_{doc.Type}".ToUpperInvariant();

        if (existingEvents.Any(e => e.SourceId == doc.Id && e.RuleCode == ruleCode))
            return null;

        if (!ScoringRules.DocumentPoints.TryGetValue(doc.Type, out var points))
            return null;

        return new ScoreEvent
        {
            BusinessId = doc.BusinessId,
            RuleCode = ruleCode,
            Points = -points,
            Reason = $"{Describe(doc.Type)} expired (points removed until renewed)",
            SourceId = doc.Id
        };
    }

    public ScoreEvent ForEndorsement(Endorsement endorsement, int previousCountOfSameType)
    {
        var isSupplier = endorsement.EndorserType == EndorserType.Supplier;
        var points = isSupplier ? ScoringRules.SupplierEndorsementPoints : ScoringRules.CustomerEndorsementPoints;
        var cap = isSupplier ? ScoringRules.SupplierEndorsementCap : ScoringRules.CustomerEndorsementCap;
        var label = isSupplier ? "Supplier" : "Customer";

        var capReached = previousCountOfSameType >= cap;

        // Still recorded when capped, so the audit trail explains why no points were added
        return new ScoreEvent
        {
            BusinessId = endorsement.BusinessId,
            RuleCode = $"ENDORSEMENT_{label}".ToUpperInvariant(),
            Points = capReached ? 0 : points,
            Reason = capReached
                ? $"{label} endorsement received (cap of {cap} reached, no points added)"
                : $"{label} endorsement received",
            SourceId = endorsement.Id
        };
    }

    public int CalculateScore(IEnumerable<ScoreEvent> events) =>
        Math.Clamp(events.Sum(e => e.Points), ScoringRules.MinScore, ScoringRules.MaxScore);

    public string GetBand(int score) => score switch
    {
        < 30 => "Low",
        < 60 => "Building",
        _ => "Trusted"
    };

    private static string Describe(DocumentType type) => type switch
    {
        DocumentType.CipcRegistration => "CIPC registration",
        DocumentType.TradingPermit => "Trading permit",
        DocumentType.HealthCertificate => "Health certificate",
        DocumentType.SarsTaxNumber => "SARS tax number",
        _ => type.ToString()
    };
}
