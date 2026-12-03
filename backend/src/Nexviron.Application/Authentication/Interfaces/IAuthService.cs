
using Nexviron.Application.Authentication.DTOs;

namespace Nexviron.Application.Authentication.Interfaces;

public interface IAuthService
{
    Task<AuthResponse> RegisterAsync(RegisterRequest request);

    Task<AuthTokenResult> LoginAsync(LoginRequest request);

    Task<AuthTokenResult> RefreshTokenAsync(
        RefreshTokenRequest request);

    Task LogoutAsync(LogoutRequest request);
}
