using System.Security.Claims;
using Backend.Dtos;
using Backend.Models;
using Backend.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Backend.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;

    public AuthController(
        AuthService authService)
    {
        _authService = authService;
    }

    [AllowAnonymous]
    [HttpGet("setup-required")]
    public async Task<IActionResult> SetupRequired()
    {
        var required =
            await _authService
                .SetupRequiredAsync();

        return Ok(new
        {
            required
        });
    }

    [AllowAnonymous]
    [EnableRateLimiting("Login")]
    [HttpPost("setup")]
    public async Task<IActionResult> Setup(
        [FromBody] SetupUserRequest request)
    {
        var user =
            await _authService
                .CreateFirstUserAsync(
                    request
                );

        await SignInUserAsync(
            user
        );

        return Ok(
            AuthService.ToDto(user)
        );
    }

    [AllowAnonymous]
    [EnableRateLimiting("Login")]
    [HttpPost("login")]
    public async Task<IActionResult> Login(
        [FromBody] LoginRequest request)
    {
        var user =
            await _authService
                .ValidateCredentialsAsync(
                    request
                );

        if (user == null)
        {
            return Unauthorized(
                "Virheellinen käyttäjätunnus tai salasana."
            );
        }

        await SignInUserAsync(
            user
        );

        return Ok(
            AuthService.ToDto(user)
        );
    }

    [Authorize]
    [HttpGet("me")]
    public IActionResult Me()
    {
        return Ok(
            new AuthUserDto
            {
                Id =
                    GetCurrentUserId(),

                Name =
                    User.FindFirstValue(
                        ClaimTypes.Name
                    )
                    ?? string.Empty,

                Username =
                    User.FindFirstValue(
                        "username"
                    )
                    ?? string.Empty,

                Role =
                    User.FindFirstValue(
                        ClaimTypes.Role
                    )
                    ?? string.Empty
            }
        );
    }

    [Authorize]
    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePassword(
        [FromBody] ChangePasswordRequest request)
    {
        await _authService
            .ChangePasswordAsync(
                GetCurrentUserId(),
                request
            );

        return NoContent();
    }

    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(
            CookieAuthenticationDefaults
                .AuthenticationScheme
        );

        return NoContent();
    }

    private long GetCurrentUserId()
    {
        var value =
            User.FindFirstValue(
                ClaimTypes.NameIdentifier
            );

        if (!long.TryParse(
            value,
            out var userId))
        {
            throw new UnauthorizedAccessException(
                "Käyttäjän tunnistaminen epäonnistui."
            );
        }

        return userId;
    }

    private async Task SignInUserAsync(
        User user)
    {
        var claims =
            new List<Claim>
            {
                new(
                    ClaimTypes.NameIdentifier,
                    user.Id.ToString()
                ),

                new(
                    ClaimTypes.Name,
                    user.Name
                ),

                new(
                    "username",
                    user.Username
                ),

                new(
                    ClaimTypes.Role,
                    user.Role
                )
            };

        var identity =
            new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults
                    .AuthenticationScheme
            );

        var principal =
            new ClaimsPrincipal(
                identity
            );

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults
                .AuthenticationScheme,
            principal,
            new AuthenticationProperties
            {
                IsPersistent = true,

                ExpiresUtc =
                    DateTimeOffset.UtcNow
                        .AddHours(12)
            }
        );
    }
}