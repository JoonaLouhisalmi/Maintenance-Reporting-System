using System.Security.Claims;
using Backend.Dtos;
using Backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Backend.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class IssuesController : ControllerBase
{
    private readonly IssueService _issueService;
    private readonly AttachmentService _attachmentService;

    public IssuesController(
        IssueService issueService,
        AttachmentService attachmentService)
    {
        _issueService = issueService;
        _attachmentService = attachmentService;
    }

    [HttpGet]
    public async Task<IActionResult> GetIssues()
    {
        var issues =
            await _issueService.GetIssuesAsync();

        return Ok(issues);
    }

    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetIssue(
        long id)
    {
        var issue =
            await _issueService.GetIssueAsync(id);

        if (issue == null)
        {
            return NotFound(
                "Vikailmoitusta ei löytynyt."
            );
        }

        return Ok(issue);
    }

    [HttpGet("history")]
    public async Task<IActionResult> GetHistory()
    {
        var issues =
            await _issueService.GetHistoryAsync();

        return Ok(issues);
    }

    [AllowAnonymous]
    [EnableRateLimiting("IssueCreation")]
    [HttpPost]
    public async Task<IActionResult> CreateIssue(
        [FromForm] CreateIssueRequest request)
    {
        var issue =
            await _issueService.CreateIssueAsync(
                request
            );

        return Ok(issue);
    }

    [HttpDelete(
        "{id:long}/attachments/{attachmentId:long}"
    )]
    public async Task<IActionResult> DeleteAttachment(
        long id,
        long attachmentId)
    {
        var deleted =
            await _attachmentService
                .DeleteAttachmentAsync(
                    id,
                    attachmentId
                );

        if (!deleted)
        {
            return NotFound(
                "Liitettä ei löytynyt."
            );
        }

        return NoContent();
    }

    [HttpPost("{id:long}/comments")]
    public async Task<IActionResult> AddComment(
        long id,
        [FromBody] AddCommentRequest request)
    {
        var comment =
            await _issueService.AddCommentAsync(
                id,
                request.Text,
                GetCurrentUserId(),
                GetCurrentUserName()
            );

        if (comment == null)
        {
            return NotFound(
                "Vikailmoitusta ei löytynyt."
            );
        }

        return Ok(comment);
    }

    [HttpPost("{id:long}/start")]
    public async Task<IActionResult> StartIssue(
        long id)
    {
        var issue =
            await _issueService.StartIssueAsync(
                id,
                GetCurrentUserId(),
                GetCurrentUserName()
            );

        if (issue == null)
        {
            return NotFound(
                "Vikailmoitusta ei löytynyt."
            );
        }

        return Ok(issue);
    }

    [HttpPost("{id:long}/complete")]
    public async Task<IActionResult> CompleteIssue(
        long id,
        [FromBody] CompleteIssueRequest request)
    {
        var issue =
            await _issueService.CompleteIssueAsync(
                id,
                GetCurrentUserId(),
                GetCurrentUserName(),
                request.ResolutionDescription
            );

        if (issue == null)
        {
            return NotFound(
                "Vikailmoitusta ei löytynyt."
            );
        }

        return Ok(issue);
    }

    [HttpPost("{id:long}/cancel")]
    public async Task<IActionResult> CancelIssue(
        long id,
        [FromBody] CancelIssueRequest request)
    {
        var issue =
            await _issueService.CancelIssueAsync(
                id,
                GetCurrentUserId(),
                GetCurrentUserName(),
                request.CancellationReason
            );

        if (issue == null)
        {
            return NotFound(
                "Vikailmoitusta ei löytynyt."
            );
        }

        return Ok(issue);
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

    private string GetCurrentUserName()
    {
        return User.FindFirstValue(
            ClaimTypes.Name
        )
        ?? throw new UnauthorizedAccessException(
            "Käyttäjän tunnistaminen epäonnistui."
        );
    }
}