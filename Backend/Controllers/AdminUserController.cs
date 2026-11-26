using System.Security.Claims;
using Backend.Constants;
using Backend.Dtos;
using Backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

[Authorize(Roles = UserRoles.Admin)]
[ApiController]
[Route("api/admin/users")]
public class AdminUserController : ControllerBase
{
    private readonly UserAdminService
        _userAdminService;

    public AdminUserController(
        UserAdminService userAdminService)
    {
        _userAdminService =
            userAdminService;
    }

    [HttpGet]
    public async Task<IActionResult> GetUsers()
    {
        var users =
            await _userAdminService
                .GetUsersAsync();

        return Ok(users);
    }

    [HttpPost]
    public async Task<IActionResult> CreateUser(
        [FromBody] CreateUserRequest request)
    {
        var user =
            await _userAdminService
                .CreateUserAsync(
                    request
                );

        return Ok(user);
    }

    [HttpPatch("{id:long}/active")]
    public async Task<IActionResult> SetActive(
        long id,
        [FromBody]
        UpdateUserActiveRequest request)
    {
        var user =
            await _userAdminService
                .SetActiveAsync(
                    id,
                    request.Active,
                    GetCurrentUserId()
                );

        if (user == null)
        {
            return NotFound(
                "Käyttäjää ei löytynyt."
            );
        }

        return Ok(user);
    }

    [HttpPatch("{id:long}/role")]
    public async Task<IActionResult> SetRole(
        long id,
        [FromBody]
        UpdateUserRoleRequest request)
    {
        var user =
            await _userAdminService
                .SetRoleAsync(
                    id,
                    request.Role,
                    GetCurrentUserId()
                );

        if (user == null)
        {
            return NotFound(
                "Käyttäjää ei löytynyt."
            );
        }

        return Ok(user);
    }

    [HttpPost(
        "{id:long}/reset-password"
    )]
    public async Task<IActionResult> ResetPassword(
        long id,
        [FromBody]
        ResetPasswordRequest request)
    {
        var found =
            await _userAdminService
                .ResetPasswordAsync(
                    id,
                    request.NewPassword
                );

        if (!found)
        {
            return NotFound(
                "Käyttäjää ei löytynyt."
            );
        }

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
}