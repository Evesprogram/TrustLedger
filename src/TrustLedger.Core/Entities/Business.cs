using TrustLedger.Core.Enums;

namespace TrustLedger.Core.Entities;

public class Business
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public BusinessType Type { get; set; }
    public string Area { get; set; } = string.Empty;
    public string OwnerName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public List<ComplianceDocument> Documents { get; set; } = new();
    public List<Endorsement> Endorsements { get; set; } = new();
    public List<ScoreEvent> ScoreEvents { get; set; } = new();
}