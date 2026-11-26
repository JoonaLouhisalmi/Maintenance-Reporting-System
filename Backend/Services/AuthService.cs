using Backend.Constants;
using Backend.Data;
using Backend.Dtos;
using Backend.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Backend.Services;

public class AuthService
{
    private readonly AppDbContext _dbContext;

    public AuthService(
        AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<bool>
        SetupRequiredAsync()
    {
        return !await _dbContext.Users
            .AnyAsync();
    }

    public async Task<User>
        CreateFirstUserAsync(
            SetupUserRequest request)
    {
        if (
            await _dbContext.Users
                .AnyAsync())
        {
            throw new InvalidOperationException(
                "Ensimmäinen käyttäjä on jo luotu."
            );
        }

        ValidatePassword(
            request.Password
        );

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

        var user =
            new User
            {
                Name =
                    request.Name.Trim(),

                Username =
                    request.Username
                        .Trim()
                        .ToLowerInvariant(),

                Role =
                    UserRoles.Admin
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

        return user;
    }

    public async Task<User?>
        ValidateCredentialsAsync(
            LoginRequest request)
    {
        var username =
            request.Username
                .Trim()
                .ToLowerInvariant();

        var user =
            await _dbContext.Users
                .FirstOrDefaultAsync(
                    user =>
                        user.Username == username &&
                        user.Active
                );

        if (user == null)
        {
            return null;
        }

        var hasher =
            new PasswordHasher<User>();

        var result =
            hasher.VerifyHashedPassword(
                user,
                user.PasswordHash,
                request.Password
            );

        if (
            result ==
            PasswordVerificationResult.Failed)
        {
            return null;
        }

        if (
            result ==
            PasswordVerificationResult
                .SuccessRehashNeeded)
        {
            user.PasswordHash =
                hasher.HashPassword(
                    user,
                    request.Password
                );

            await _dbContext
                .SaveChangesAsync();
        }

        return user;
    }

    public async Task ChangePasswordAsync(
        long userId,
        ChangePasswordRequest request)
    {
        ValidatePassword(
            request.NewPassword
        );

        var user =
            await _dbContext.Users
                .FindAsync(userId);

        if (user == null)
        {
            throw new InvalidOperationException(
                "Käyttäjää ei löytynyt."
            );
        }

        var hasher =
            new PasswordHasher<User>();

        var result =
            hasher.VerifyHashedPassword(
                user,
                user.PasswordHash,
                request.CurrentPassword
            );

        if (
            result ==
            PasswordVerificationResult.Failed)
        {
            throw new UnauthorizedAccessException(
                "Nykyinen salasana on väärä."
            );
        }

        user.PasswordHash =
            hasher.HashPassword(
                user,
                request.NewPassword
            );

        await _dbContext.SaveChangesAsync();
    }

    public static AuthUserDto ToDto(
        User user)
    {
        return new AuthUserDto
        {
            Id = user.Id,
            Name = user.Name,
            Username = user.Username,
            Role = user.Role
        };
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
}