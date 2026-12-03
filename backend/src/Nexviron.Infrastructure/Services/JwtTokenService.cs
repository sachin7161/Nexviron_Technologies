
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

using Nexviron.Application.Authentication.Interfaces;

namespace Nexviron.Infrastructure.Services;

public class JwtTokenService : IJwtTokenService
{
    private readonly string _jwtSecret;
    private readonly string _jwtIssuer;
    private readonly string _jwtAudience;
    private readonly int _jwtExpiryMinutes;

    public JwtTokenService()
    {
        _jwtSecret =
            Environment.GetEnvironmentVariable("JWT_SECRET")
            ?? throw new InvalidOperationException(
                "JWT_SECRET is not configured.");

        _jwtIssuer =
            Environment.GetEnvironmentVariable("JWT_ISSUER")
            ?? "NexvironTechnologies";

        _jwtAudience =
            Environment.GetEnvironmentVariable("JWT_AUDIENCE")
            ?? "NexvironTechnologiesClient";

        _jwtExpiryMinutes =
            int.TryParse(
                Environment.GetEnvironmentVariable(
                    "JWT_EXPIRY_MINUTES"),
                out var expiry)
                ? expiry
                : 60;
    }

    public Task<string> GenerateTokenAsync(
        string userId,
        string email,
        string fullName,
        IList<string> roles)
    {
        var claims = new List<Claim>
        {
            new Claim(
                JwtRegisteredClaimNames.Sub,
                userId),

            new Claim(
                JwtRegisteredClaimNames.Email,
                email),

            new Claim(
                ClaimTypes.Name,
                fullName),

            new Claim(
                ClaimTypes.NameIdentifier,
                userId)
        };

        foreach (var role in roles)
        {
            claims.Add(
                new Claim(
                    ClaimTypes.Role,
                    role));
        }

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_jwtSecret));

        var credentials = new SigningCredentials(
            key,
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _jwtIssuer,
            audience: _jwtAudience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(
                _jwtExpiryMinutes),
            signingCredentials: credentials);

        var tokenString =
            new JwtSecurityTokenHandler()
                .WriteToken(token);

        return Task.FromResult(tokenString);
    }
}
