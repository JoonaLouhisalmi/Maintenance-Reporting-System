using Backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

[Authorize]
[ApiController]
[Route("uploads")]
public class AttachmentsController
    : ControllerBase
{
    private readonly AttachmentService
        _attachmentService;

    public AttachmentsController(
        AttachmentService attachmentService)
    {
        _attachmentService =
            attachmentService;
    }

    [HttpGet("{storedFileName}")]
    public async Task<IActionResult>
        GetAttachment(
            string storedFileName)
    {
        var attachment =
            await _attachmentService
                .GetAttachmentFileAsync(
                    storedFileName
                );

        if (attachment == null)
        {
            return NotFound(
                "Liitetiedostoa ei löytynyt."
            );
        }

        Response.Headers[
            "X-Content-Type-Options"
        ] = "nosniff";

        Response.Headers[
            "Cache-Control"
        ] = "private, max-age=300";

        return new PhysicalFileResult(
            attachment.Value.PhysicalPath,
            attachment.Value.ContentType
        )
        {
            EnableRangeProcessing =
                true
        };
    }
}