namespace Backend.Models;

public class StatusHistory
{
    public long Id { get; set; }

    public long IssueId { get; set; }

    public string Status { get; set; } = string.Empty;

    public long? ChangedByUserId { get; set; }

    public string? ChangedByName { get; set; }

    public DateTime ChangedAt { get; set; } =
        DateTime.UtcNow;
}