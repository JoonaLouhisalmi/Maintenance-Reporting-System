using Microsoft.AspNetCore.Http;

namespace Backend.Dtos;

public class AttachmentDto
{
    public long Id { get; set; }

    public string OriginalFileName { get; set; } =
        string.Empty;

    public string ContentType { get; set; } =
        string.Empty;

    public string FilePath { get; set; } =
        string.Empty;
}

public class CommentDto
{
    public long Id { get; set; }

    public string Text { get; set; } =
        string.Empty;

    public long? AuthorUserId { get; set; }

    public string? AuthorName { get; set; }

    public DateTime CreatedAt { get; set; }
}

public class StatusHistoryDto
{
    public long Id { get; set; }

    public string Status { get; set; } =
        string.Empty;

    public long? ChangedByUserId { get; set; }

    public string? ChangedByName { get; set; }

    public DateTime ChangedAt { get; set; }
}

public class IssueDto
{
    public long Id { get; set; }

    public string Description { get; set; } =
        string.Empty;

    public string ReporterName { get; set; } =
        string.Empty;

    public string Status { get; set; } =
        string.Empty;

    public DateTime CreatedAt { get; set; }

    public DateTime? CompletedAt { get; set; }

    public string? ResolutionDescription { get; set; }

    public DateTime? CancelledAt { get; set; }

    public string? CancellationReason { get; set; }

    public long? AssignedToUserId { get; set; }

    public string? AssignedToName { get; set; }

    public List<AttachmentDto> Attachments { get; set; } =
        [];

    public List<CommentDto> Comments { get; set; } =
        [];

    public List<StatusHistoryDto> StatusHistory { get; set; } =
        [];
}

public class IssueStateDto
{
    public long Id { get; set; }

    public string Description { get; set; } =
        string.Empty;

    public string ReporterName { get; set; } =
        string.Empty;

    public string Status { get; set; } =
        string.Empty;

    public DateTime CreatedAt { get; set; }

    public DateTime? CompletedAt { get; set; }

    public string? ResolutionDescription { get; set; }

    public DateTime? CancelledAt { get; set; }

    public string? CancellationReason { get; set; }

    public long? AssignedToUserId { get; set; }

    public string? AssignedToName { get; set; }
}

public class CreateIssueResponse : IssueDto
{
    public int ReceivedFiles { get; set; }
}

public class CreateIssueRequest
{
    public string Description { get; set; } =
        string.Empty;

    public string ReporterName { get; set; } =
        string.Empty;

    public List<IFormFile> Files { get; set; } =
        [];
}

public class AddCommentRequest
{
    public string Text { get; set; } =
        string.Empty;
}

public class CompleteIssueRequest
{
    public string ResolutionDescription { get; set; } =
        string.Empty;
}

public class CancelIssueRequest
{
    public string CancellationReason { get; set; } =
        string.Empty;
}