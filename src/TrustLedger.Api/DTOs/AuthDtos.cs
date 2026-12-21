using System.ComponentModel.DataAnnotations;

namespace TrustLedger.Api.Dtos;

public record LoginRequest(
    [Required] string Username,
    [Required] string Password);

public record LoginResponse(string Token, DateTime ExpiresAt);
