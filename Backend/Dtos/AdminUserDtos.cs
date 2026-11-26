namespace Backend.Dtos;

public class AdminUserDto
{
    public long Id { get; set; }

    public string Name { get; set; } =
        string.Empty;

    public string Username { get; set; } =
        string.Empty;

    public string Role { get; set; } =
        string.Empty;

    public bool Active { get; set; }

    public DateTime CreatedAt { get; set; }
}

public class CreateUserRequest
{
    public string Name { get; set; } =
        string.Empty;

    public string Username { get; set; } =
        string.Empty;

    public string Password { get; set; } =
        string.Empty;

    public string Role { get; set; } =
        "MAINTENANCE";
}

public class UpdateUserActiveRequest
{
    public bool Active { get; set; }
}

public class UpdateUserRoleRequest
{
    public string Role { get; set; } =
        string.Empty;
}

public class ResetPasswordRequest
{
    public string NewPassword { get; set; } =
        string.Empty;
}