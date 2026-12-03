
using System;
using System.Linq;
using System.Threading.Tasks;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using Nexviron.Application.Authentication.DTOs;
using Nexviron.Application.Authentication.Interfaces;

namespace Nexviron.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private const string RefreshCookieName = "nexviron_refresh";

    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    // Only authenticated Admin or SuperAdmin can register users.
    [Authorize(Roles = "Admin,SuperAdmin")]
    [HttpPost("register")]
    public async Task<IActionResult> Register(
        [FromBody] RegisterRequest request)
    {
        var response = await _authService.RegisterAsync(request);

        return Ok(response);
    }

    // Login
    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login(
        [FromBody] LoginRequest request)
    {
        try
        {
            var result = await _authService.LoginAsync(request);

            if (!HasAdminAccess(result.Response.Roles))
            {
                await _authService.LogoutAsync(
                    new LogoutRequest
                    {
                        RefreshToken = result.RefreshToken
                    });

                ClearRefreshTokenCookie();

                return Unauthorized(new
                {
                    message = "This account is not authorized for the Admin Portal."
                });
            }

            SetRefreshTokenCookie(result.RefreshToken);

            // Access token is returned in the response.
            // Refresh token is stored in an HttpOnly cookie.
            return Ok(result.Response);
        }
        catch (UnauthorizedAccessException)
        {
            ClearRefreshTokenCookie();

            return Unauthorized(new
            {
                message = "Invalid email or password."
            });
        }
    }

    // Refresh access token using the HttpOnly cookie.
    [AllowAnonymous]
    [HttpPost("refresh-token")]
    public async Task<IActionResult> RefreshToken()
    {
        var refreshToken = Request.Cookies[RefreshCookieName];

        if (string.IsNullOrWhiteSpace(refreshToken))
        {
            ClearRefreshTokenCookie();

            return Unauthorized(new
            {
                message = "Refresh token is missing or expired."
            });
        }

        try
        {
            var result = await _authService.RefreshTokenAsync(
                new RefreshTokenRequest
                {
                    RefreshToken = refreshToken
                });

            if (!HasAdminAccess(result.Response.Roles))
            {
                await _authService.LogoutAsync(
                    new LogoutRequest
                    {
                        RefreshToken = result.RefreshToken
                    });

                ClearRefreshTokenCookie();

                return Unauthorized(new
                {
                    message = "Admin access is required."
                });
            }

            SetRefreshTokenCookie(result.RefreshToken);

            return Ok(result.Response);
        }
        catch (UnauthorizedAccessException)
        {
            ClearRefreshTokenCookie();

            return Unauthorized(new
            {
                message = "Refresh token is invalid or expired."
            });
        }
    }

    // Logout
    [AllowAnonymous]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        var refreshToken = Request.Cookies[RefreshCookieName];

        try
        {
            if (!string.IsNullOrWhiteSpace(refreshToken))
            {
                await _authService.LogoutAsync(
                    new LogoutRequest
                    {
                        RefreshToken = refreshToken
                    });
            }

            return Ok(new
            {
                message = "Logged out successfully."
            });
        }
        finally
        {
            ClearRefreshTokenCookie();
        }
    }

    private static bool HasAdminAccess(
        System.Collections.Generic.IEnumerable<string> roles)
    {
        return roles.Any(role =>
            string.Equals(
                role,
                "Admin",
                StringComparison.OrdinalIgnoreCase)
            ||
            string.Equals(
                role,
                "SuperAdmin",
                StringComparison.OrdinalIgnoreCase));
    }

    private void SetRefreshTokenCookie(string refreshToken)
    {
        Response.Cookies.Append(
            RefreshCookieName,
            refreshToken,
            new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Lax,
                Path = "/api/Auth",
                Expires = DateTimeOffset.UtcNow.AddDays(7),
                IsEssential = true
            });
    }

    private void ClearRefreshTokenCookie()
    {
        Response.Cookies.Delete(
            RefreshCookieName,
            new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Lax,
                Path = "/api/Auth"
            });
    }
}
