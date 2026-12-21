using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using TrustLedger.Api.Dtos;

namespace TrustLedger.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IConfiguration _config;

    public AuthController(IConfiguration config) => _config = config;

    [HttpPost("login")]
    public ActionResult<LoginResponse> Login(LoginRequest request)
    {
        var expectedUser = _config["Admin:Username"] ?? string.Empty;
        var expectedPass = _config["Admin:Password"] ?? string.Empty;

        // Constant-time comparison so response timing doesn't leak information
        var userOk = CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(request.Username), Encoding.UTF8.GetBytes(expectedUser));
        var passOk = CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(request.Password), Encoding.UTF8.GetBytes(expectedPass));

        if (!userOk || !passOk || string.IsNullOrEmpty(expectedPass))
            return Unauthorized();

        var expiresAt = DateTime.UtcNow.AddMinutes(_config.GetValue("Jwt:ExpiresMinutes", 60));
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));

        var descriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim("sub", request.Username),
                new Claim("role", "Admin")
            }),
            Issuer = _config["Jwt:Issuer"],
            Audience = _config["Jwt:Audience"],
            Expires = expiresAt,
            SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
        };

        var token = new JsonWebTokenHandler().CreateToken(descriptor);
        return new LoginResponse(token, expiresAt);
    }
}
