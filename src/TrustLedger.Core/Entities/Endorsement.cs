using TrustLedger.Core.Enums;

namespace TrustLedger.Core.Entities;

public class Endorsement
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid BusinessId { get; set; }
    public Business? Business { get; set; }

    public EndorserType EndorserType { get; set; }
    public int Rating { get; set; }          // 1 to 5
    public string? Comment { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
