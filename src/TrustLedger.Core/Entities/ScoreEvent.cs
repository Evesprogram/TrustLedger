namespace TrustLedger.Core.Entities;

public class ScoreEvent
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid BusinessId { get; set; }
    public Business? Business { get; set; }

    public string RuleCode { get; set; } = string.Empty;  // e.g. "DOC_VERIFIED_CIPC"
    public int Points { get; set; }                       // can be negative
    public string Reason { get; set; } = string.Empty;    // human-readable
    public Guid? SourceId { get; set; }                   // the document or endorsement that caused it
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
