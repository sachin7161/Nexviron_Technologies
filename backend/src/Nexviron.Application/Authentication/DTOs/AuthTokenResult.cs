
namespace Nexviron.Application.Authentication.DTOs;

public sealed class AuthTokenResult
{
    public AuthResponse Response { get; init; } = new();

    public string RefreshToken { get; init; } = string.Empty;
}
