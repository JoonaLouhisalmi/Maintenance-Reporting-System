using Backend.Constants;
using Backend.Data;
using Backend.Dtos;
using Backend.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Backend.Services;

public class UserAdminService
{
    private readonly AppDbContext _dbContext;

    public UserAdminService(
        AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<AdminUserDto>>
        GetUsersAsync()
    {
        return await _dbContext.Users
            .OrderBy(user => user.Name)
            .Select(user =>
                new AdminUserDto
                {
                    Id = user.Id,
                    Name = user.Name,
                    Username = user.Username,
                    Role = user.Role,
                    Active = user.Active,
                    CreatedAt = user.CreatedAt
                })
            .ToListAsync();
    }

    public async Task<AdminUserDto>
        CreateUserAsync(
            CreateUserRequest request)
    {
        if (string.IsNullOrWhiteSpace(
            request.Name))
        {
            throw new ArgumentException(
                "Nimi on pakollinen."
            );
        }

        if (string.IsNullOrWhiteSpace(
            request.Username))
        {
            throw new ArgumentException(
                "Käyttäjätunnus on pakollinen."
            );
        }

        ValidatePassword(
            request.Password
        );

        var role =
            NormalizeRole(
                request.Role
            );

        var username =
            request.Username
                .Trim()
                .ToLowerInvariant();

        var exists =
            await _dbContext.Users
                .AnyAsync(
                    user =>
                        user.Username == username
                );

        if (exists)
        {
            throw new InvalidOperationException(
                "Käyttäjätunnus on jo käytössä."
            );
        }

        var user =
            new User
            {
                Name =
                    request.Name.Trim(),

                Username =
                    username,

                Role =
                    role,

                Active =
                    true
            };

        var hasher =
            new PasswordHasher<User>();

        user.PasswordHash =
            hasher.HashPassword(
                user,
                request.Password
            );

        _dbContext.Users.Add(
            user
        );

        await _dbContext.SaveChangesAsync();

        return ToDto(
            user
        );
    }

    public async Task<AdminUserDto?>
        SetActiveAsync(
            long userId,
            bool active,
            long currentUserId)
    {
        var user =
            await _dbContext.Users
                .FindAsync(userId);

        if (user == null)
        {
            return null;
        }

        if (
            user.Id == currentUserId &&
            !active)
        {
            throw new InvalidOperationException(
                "Et voi poistaa omaa käyttäjääsi käytöstä."
            );
        }

        user.Active =
            active;

        await _dbContext.SaveChangesAsync();

        return ToDto(
            user
        );
    }

    public async Task<AdminUserDto?>
        SetRoleAsync(
            long userId,
            string role,
            long currentUserId)
    {
        var user =
            await _dbContext.Users
                .FindAsync(userId);

        if (user == null)
        {
            return null;
        }

        var normalizedRole =
            NormalizeRole(
                role
            );

        if (
            user.Id == currentUserId &&
            normalizedRole !=
                UserRoles.Admin)
        {
            throw new InvalidOperationException(
                "Et voi poistaa omaa ylläpitäjärooliasi."
            );
        }

        user.Role =
            normalizedRole;

        await _dbContext.SaveChangesAsync();

        return ToDto(
            user
        );
    }

    public async Task<bool>
        ResetPasswordAsync(
            long userId,
            string newPassword)
    {
        ValidatePassword(
            newPassword
        );

        var user =
            await _dbContext.Users
                .FindAsync(userId);

        if (user == null)
        {
            return false;
        }

        var hasher =
            new PasswordHasher<User>();

        user.PasswordHash =
            hasher.HashPassword(
                user,
                newPassword
            );

        await _dbContext.SaveChangesAsync();

        return true;
    }

    private static string NormalizeRole(
        string role)
    {
        var normalized =
            role
                .Trim()
                .ToUpperInvariant();

        if (
            normalized !=
                UserRoles.Admin &&
            normalized !=
                UserRoles.Maintenance)
        {
            throw new ArgumentException(
                "Virheellinen käyttäjärooli."
            );
        }

        return normalized;
    }

    private static void ValidatePassword(
        string password)
    {
        if (
            string.IsNullOrWhiteSpace(password) ||
            password.Length < 8)
        {
            throw new ArgumentException(
                "Salasanassa pitää olla vähintään 8 merkkiä."
            );
        }
    }

    private static AdminUserDto ToDto(
        User user)
    {
        return new AdminUserDto
        {
            Id = user.Id,
            Name = user.Name,
            Username = user.Username,
            Role = user.Role,
            Active = user.Active,
            CreatedAt = user.CreatedAt
        };
    }
}