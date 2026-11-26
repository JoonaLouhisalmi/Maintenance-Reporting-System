namespace Backend.Models;

public class Comment
{
    public long Id { get; set; }

    public long IssueId { get; set; }

    public string Text { get; set; } = string.Empty;

    public long? AuthorUserId { get; set; }

    public string? AuthorName { get; set; }

    public DateTime CreatedAt { get; set; } =
        DateTime.UtcNow;
}