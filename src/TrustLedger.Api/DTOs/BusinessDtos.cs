using System.ComponentModel.DataAnnotations;
using TrustLedger.Core.Enums;

namespace TrustLedger.Api.Dtos;

public record CreateBusinessRequest(
    [Required, MaxLength(150)] string Name,
    [Required] BusinessType Type,
    [Required, MaxLength(100)] string Area,
    [Required, MaxLength(150)] string OwnerName);

public record BusinessResponse(
    Guid Id,
    string Name,
    string Type,
    string Area,
    string OwnerName,
    DateTime CreatedAt);