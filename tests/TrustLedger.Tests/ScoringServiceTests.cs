using TrustLedger.Core.Entities;
using TrustLedger.Core.Enums;
using TrustLedger.Core.Scoring;

namespace TrustLedger.Tests;

public class ScoringServiceTests
{
    private readonly ScoringService _scoring = new();
    private static readonly Guid BusinessId = Guid.NewGuid();

    private static ComplianceDocument Doc(DocumentType type) =>
        new() { BusinessId = BusinessId, Type = type, Status = DocumentStatus.Verified };

    private static Endorsement Endorse(EndorserType type) =>
        new() { BusinessId = BusinessId, EndorserType = type, Rating = 5 };

    private static ScoreEvent Event(int points) =>
        new() { BusinessId = BusinessId, Points = points, RuleCode = "TEST", Reason = "Test" };

    // ---------- Document verification ----------

    [Theory]
    [InlineData(DocumentType.CipcRegistration, 20)]
    [InlineData(DocumentType.TradingPermit, 15)]
    [InlineData(DocumentType.HealthCertificate, 10)]
    [InlineData(DocumentType.SarsTaxNumber, 15)]
    public void ForDocumentVerified_AwardsCorrectPointsPerDocumentType(DocumentType type, int expectedPoints)
    {
        var result = _scoring.ForDocumentVerified(Doc(type), Array.Empty<ScoreEvent>());

        Assert.NotNull(result);
        Assert.Equal(expectedPoints, result.Points);
        Assert.Contains("verified", result.Reason);
    }

    [Fact]
    public void ForDocumentVerified_SameDocumentTwice_DoesNotAwardPointsAgain()
    {
        var doc = Doc(DocumentType.CipcRegistration);
        var first = _scoring.ForDocumentVerified(doc, Array.Empty<ScoreEvent>());

        var second = _scoring.ForDocumentVerified(doc, new[] { first! });

        Assert.Null(second);
    }

    // ---------- Document expiry ----------

    [Fact]
    public void ForDocumentExpired_RemovesAllOfThatDocumentsPoints()
    {
        var result = _scoring.ForDocumentExpired(Doc(DocumentType.CipcRegistration), Array.Empty<ScoreEvent>());

        Assert.NotNull(result);
        Assert.Equal(-20, result.Points);
        Assert.Contains("expired", result.Reason);
    }

    [Fact]
    public void ForDocumentExpired_SameDocumentTwice_DoesNotPenaliseAgain()
    {
        var doc = Doc(DocumentType.TradingPermit);
        var first = _scoring.ForDocumentExpired(doc, Array.Empty<ScoreEvent>());

        var second = _scoring.ForDocumentExpired(doc, new[] { first! });

        Assert.Null(second);
    }

    // ---------- Endorsements ----------

    [Fact]
    public void ForEndorsement_SupplierUnderCap_AwardsFivePoints()
    {
        var result = _scoring.ForEndorsement(Endorse(EndorserType.Supplier), previousCountOfSameType: 0);

        Assert.Equal(5, result.Points);
    }

    [Fact]
    public void ForEndorsement_SupplierAtCap_RecordsZeroPointsAndExplainsWhy()
    {
        var result = _scoring.ForEndorsement(Endorse(EndorserType.Supplier), previousCountOfSameType: 4);

        Assert.Equal(0, result.Points);
        Assert.Contains("cap", result.Reason);
    }

    [Fact]
    public void ForEndorsement_CustomerUnderCap_AwardsTwoPoints()
    {
        var result = _scoring.ForEndorsement(Endorse(EndorserType.Customer), previousCountOfSameType: 3);

        Assert.Equal(2, result.Points);
    }

    // ---------- Score calculation ----------

    [Fact]
    public void CalculateScore_SumsAllEventPoints()
    {
        var events = new[] { Event(20), Event(5), Event(-10) };

        Assert.Equal(15, _scoring.CalculateScore(events));
    }

    [Fact]
    public void CalculateScore_NeverGoesBelowZero()
    {
        var events = new[] { Event(-50) };

        Assert.Equal(0, _scoring.CalculateScore(events));
    }

    [Fact]
    public void CalculateScore_NeverGoesAboveOneHundred()
    {
        var events = new[] { Event(80), Event(70) };

        Assert.Equal(100, _scoring.CalculateScore(events));
    }

    // ---------- Bands (boundary testing) ----------

    [Theory]
    [InlineData(0, "Low")]
    [InlineData(29, "Low")]
    [InlineData(30, "Building")]
    [InlineData(59, "Building")]
    [InlineData(60, "Trusted")]
    [InlineData(100, "Trusted")]
    public void GetBand_ReturnsCorrectBandAtBoundaries(int score, string expectedBand)
    {
        Assert.Equal(expectedBand, _scoring.GetBand(score));
    }
}
