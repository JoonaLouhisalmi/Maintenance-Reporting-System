using Backend.Constants;

namespace Backend.Models;

public class User
{
    public long Id { get; set; }

    public string Name { get; set; } =
        string.Empty;

    public string Username { get; set; } =
        string.Empty;

    public string PasswordHash { get; set; } =
        string.Empty;

    public string Role { get; set; } =
        UserRoles.Maintenance;

    public bool Active { get; set; } =
        true;

    public DateTime CreatedAt { get; set; } =
        DateTime.UtcNow;
}