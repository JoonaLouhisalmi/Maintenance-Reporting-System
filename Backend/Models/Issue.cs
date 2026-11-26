using Backend.Constants;

namespace Backend.Models;

public class Issue
{
    public long Id { get; set; }

    public string Description { get; set; } = string.Empty;

    public string ReporterName { get; set; } = string.Empty;

    public string Status { get; set; } = IssueStatuses.New;

    public DateTime CreatedAt { get; set; } =
        DateTime.UtcNow;

    public DateTime? CompletedAt { get; set; }

    public string? ResolutionDescription { get; set; }

    public DateTime? CancelledAt { get; set; }

    public string? CancellationReason { get; set; }

    public long? AssignedToUserId { get; set; }

    public string? AssignedToName { get; set; }
}