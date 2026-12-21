using TrustLedger.Core.Enums;

namespace TrustLedger.Core.Scoring;

public static class ScoringRules
{
    public static readonly IReadOnlyDictionary<DocumentType, int> DocumentPoints =
        new Dictionary<DocumentType, int>
        {
            { DocumentType.CipcRegistration, 20 },
            { DocumentType.TradingPermit, 15 },
            { DocumentType.HealthCertificate, 10 },
            { DocumentType.SarsTaxNumber, 15 }
        };

    public const int SupplierEndorsementPoints = 5;
    public const int SupplierEndorsementCap = 4;      // max 20 points
    public const int CustomerEndorsementPoints = 2;
    public const int CustomerEndorsementCap = 10;     // max 20 points
    public const int ExpiredDocumentPenalty = -10;

    public const int MinScore = 0;
    public const int MaxScore = 100;                  // 60 docs + 20 + 20
}
