using Backend.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Backend.Services;

public class AttachmentService
{
    private readonly AppDbContext _dbContext;

    private readonly IWebHostEnvironment
        _environment;

    private readonly IConfiguration
        _configuration;

    public AttachmentService(
        AppDbContext dbContext,
        IWebHostEnvironment environment,
        IConfiguration configuration)
    {
        _dbContext =
            dbContext;

        _environment =
            environment;

        _configuration =
            configuration;
    }

    public async Task<(
        string PhysicalPath,
        string ContentType
    )?> GetAttachmentFileAsync(
        string storedFileName)
    {
        ValidateStoredFileName(
            storedFileName
        );

        var attachment =
            await _dbContext.Attachments
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    attachment =>
                        attachment.StoredFileName ==
                        storedFileName
                );

        if (attachment == null)
        {
            return null;
        }

        var physicalPath =
            ResolveExistingPhysicalPath(
                attachment.StoredFileName
            );

        if (physicalPath == null)
        {
            return null;
        }

        return (
            physicalPath,
            attachment.ContentType
        );
    }

    public async Task<bool>
        DeleteAttachmentAsync(
            long issueId,
            long attachmentId)
    {
        var attachment =
            await _dbContext.Attachments
                .FirstOrDefaultAsync(
                    attachment =>
                        attachment.Id ==
                        attachmentId &&
                        attachment.IssueId ==
                        issueId
                );

        if (attachment == null)
        {
            return false;
        }

        var physicalPath =
            ResolveExistingPhysicalPath(
                attachment.StoredFileName
            );

        if (physicalPath != null)
        {
            try
            {
                File.Delete(
                    physicalPath
                );
            }
            catch
            {
                throw new InvalidOperationException(
                    "Liitetiedoston poistaminen levyltä epäonnistui."
                );
            }
        }

        _dbContext.Attachments.Remove(
            attachment
        );

        await _dbContext
            .SaveChangesAsync();

        return true;
    }

    private string?
        ResolveExistingPhysicalPath(
            string storedFileName)
    {
        ValidateStoredFileName(
            storedFileName
        );

        var currentPath =
            GetPhysicalPath(
                GetUploadDirectory(),
                storedFileName
            );

        return File.Exists(
            currentPath)
                ? currentPath
                : null;
    }

    private string GetUploadDirectory()
    {
        var configuredPath =
            _configuration[
                "Storage:UploadPath"
            ];

        var uploadDirectory =
            string.IsNullOrWhiteSpace(
                configuredPath)
                ? Path.Combine(
                    _environment
                        .ContentRootPath,
                    "storage",
                    "uploads"
                )
                : Path.IsPathRooted(
                    configuredPath)
                    ? configuredPath
                    : Path.Combine(
                        _environment
                            .ContentRootPath,
                        configuredPath
                    );

        return Path.GetFullPath(
            uploadDirectory
        );
    }

    private static string GetPhysicalPath(
        string uploadDirectory,
        string storedFileName)
    {
        ValidateStoredFileName(
            storedFileName
        );

        var physicalPath =
            Path.GetFullPath(
                Path.Combine(
                    uploadDirectory,
                    storedFileName
                )
            );

        var relativePath =
            Path.GetRelativePath(
                uploadDirectory,
                physicalPath
            );

        if (
            relativePath.StartsWith(
                "..",
                StringComparison.Ordinal) ||
            Path.IsPathRooted(
                relativePath))
        {
            throw new InvalidOperationException(
                "Virheellinen liitetiedoston polku."
            );
        }

        return physicalPath;
    }

    private static void
        ValidateStoredFileName(
            string storedFileName)
    {
        if (
            string.IsNullOrWhiteSpace(
                storedFileName) ||
            Path.GetFileName(
                storedFileName) !=
            storedFileName)
        {
            throw new InvalidOperationException(
                "Virheellinen liitetiedoston nimi."
            );
        }
    }
}