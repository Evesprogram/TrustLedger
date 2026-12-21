using System.ComponentModel.DataAnnotations;
using TrustLedger.Core.Enums;

namespace TrustLedger.Api.Dtos;

public record CreateEndorsementRequest(
    [Required] EndorserType EndorserType,
    [Range(1, 5)] int Rating,
    [MaxLength(500)] string? Comment);

public record EndorsementResponse(
    Guid Id,
    Guid BusinessId,
    string EndorserType,
    int Rating,
    string? Comment,
    DateTime CreatedAt);