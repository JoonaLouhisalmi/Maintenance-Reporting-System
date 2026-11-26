using Backend.Constants;
using Backend.Data;
using Backend.Dtos;
using Backend.Models;
using System.Text;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Backend.Services;

public class IssueService
{
    private const int
        MaxAttachmentCount = 5;

    private const long
        MaxImageSizeBytes =
            10L * 1024 * 1024;

    private const long
        MaxVideoSizeBytes =
            100L * 1024 * 1024;

    private const long
        MaxTotalSizeBytes =
            150L * 1024 * 1024;

    private static readonly Dictionary<
        string,
        string[]
    > AllowedFileTypes =
        new(
            StringComparer.OrdinalIgnoreCase
        )
        {
            [".jpg"] =
            [
                "image/jpeg"
            ],

            [".jpeg"] =
            [
                "image/jpeg"
            ],

            [".png"] =
            [
                "image/png"
            ],

            [".webp"] =
            [
                "image/webp"
            ],

            [".gif"] =
            [
                "image/gif"
            ],

            [".heic"] =
            [
                "image/heic",
                "image/heif"
            ],

            [".heif"] =
            [
                "image/heif",
                "image/heic"
            ],

            [".mp4"] =
            [
                "video/mp4"
            ],

            [".mov"] =
            [
                "video/quicktime",
                "video/mp4"
            ],

            [".webm"] =
            [
                "video/webm"
            ],

            [".m4v"] =
            [
                "video/x-m4v",
                "video/mp4"
            ]
        };

    private static readonly
        HashSet<string>
        AllowedHeifBrands =
            new(
                StringComparer.Ordinal
            )
            {
                "heic",
                "heix",
                "hevc",
                "hevx",
                "heim",
                "heis",
                "mif1",
                "msf1"
            };

    private readonly AppDbContext
        _dbContext;

    private readonly
        IWebHostEnvironment
        _environment;

    private readonly IConfiguration
        _configuration;

    public IssueService(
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

    public async Task<List<IssueDto>>
        GetIssuesAsync()
    {
        var issues =
            await _dbContext.Issues
                .AsNoTracking()
                .Where(issue =>
                    issue.Status ==
                        IssueStatuses.New ||
                    issue.Status ==
                        IssueStatuses
                            .InProgress)
                .OrderByDescending(
                    issue =>
                        issue.CreatedAt
                )
                .ToListAsync();

        var issueIds =
            issues
                .Select(
                    issue => issue.Id
                )
                .ToList();

        var attachments =
            issueIds.Count == 0
                ? []
                : await _dbContext
                    .Attachments
                    .AsNoTracking()
                    .Where(
                        attachment =>
                            issueIds.Contains(
                                attachment
                                    .IssueId
                            )
                    )
                    .ToListAsync();

        return issues
            .Select(
                issue =>
                    ToIssueDto(
                        issue,
                        attachments.Where(
                            attachment =>
                                attachment
                                    .IssueId ==
                                issue.Id
                        )
                    )
            )
            .ToList();
    }

    public async Task<IssueDto?>
        GetIssueAsync(
            long id)
    {
        var issue =
            await _dbContext.Issues
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    issue =>
                        issue.Id ==
                        id
                );

        if (issue == null)
        {
            return null;
        }

        var attachments =
            await _dbContext
                .Attachments
                .AsNoTracking()
                .Where(
                    attachment =>
                        attachment.IssueId ==
                        id
                )
                .ToListAsync();

        var comments =
            await _dbContext.Comments
                .AsNoTracking()
                .Where(
                    comment =>
                        comment.IssueId ==
                        id
                )
                .OrderBy(
                    comment =>
                        comment.CreatedAt
                )
                .ToListAsync();

        var statusHistory =
            await _dbContext
                .StatusHistories
                .AsNoTracking()
                .Where(
                    history =>
                        history.IssueId ==
                        id
                )
                .OrderBy(
                    history =>
                        history.ChangedAt
                )
                .ToListAsync();

        return ToIssueDto(
            issue,
            attachments,
            comments,
            statusHistory
        );
    }

    public async Task<List<IssueDto>>
        GetHistoryAsync()
    {
        var issues =
            await _dbContext.Issues
                .AsNoTracking()
                .Where(issue =>
                    issue.Status ==
                        IssueStatuses.Done ||
                    issue.Status ==
                        IssueStatuses
                            .Cancelled)
                .OrderByDescending(
                    issue =>
                        issue.CompletedAt ??
                        issue.CancelledAt ??
                        issue.CreatedAt
                )
                .ToListAsync();

        var issueIds =
            issues
                .Select(
                    issue => issue.Id
                )
                .ToList();

        var attachments =
            issueIds.Count == 0
                ? []
                : await _dbContext
                    .Attachments
                    .AsNoTracking()
                    .Where(
                        attachment =>
                            issueIds.Contains(
                                attachment
                                    .IssueId
                            )
                    )
                    .ToListAsync();

        return issues
            .Select(
                issue =>
                    ToIssueDto(
                        issue,
                        attachments.Where(
                            attachment =>
                                attachment
                                    .IssueId ==
                                issue.Id
                        )
                    )
            )
            .ToList();
    }

    public async
        Task<CreateIssueResponse>
        CreateIssueAsync(
            CreateIssueRequest request)
    {
        if (
            string.IsNullOrWhiteSpace(
                request.Description))
        {
            throw new ArgumentException(
                "Vikakuvaus on pakollinen."
            );
        }

        if (
            string.IsNullOrWhiteSpace(
                request.ReporterName))
        {
            throw new ArgumentException(
                "Ilmoittajan nimi on pakollinen."
            );
        }

        await ValidateFilesAsync(
            request.Files
        );

        var uploadDirectory =
            GetUploadDirectory();

        Directory.CreateDirectory(
            uploadDirectory
        );

        var createdFilePaths =
            new List<string>();

        await using var transaction =
            await _dbContext.Database
                .BeginTransactionAsync();

        try
        {
            var issue =
                new Issue
                {
                    Description =
                        request.Description
                            .Trim(),

                    ReporterName =
                        request.ReporterName
                            .Trim(),

                    Status =
                        IssueStatuses.New
                };

            _dbContext.Issues.Add(
                issue
            );

            await _dbContext
                .SaveChangesAsync();

            _dbContext
                .StatusHistories
                .Add(
                    new StatusHistory
                    {
                        IssueId =
                            issue.Id,

                        Status =
                            IssueStatuses.New,

                        ChangedByName =
                            issue.ReporterName
                    }
                );

            var attachments =
                new List<Attachment>();

            foreach (
                var file
                in request.Files)
            {
                var extension =
                    Path.GetExtension(
                        file.FileName
                    )
                    .ToLowerInvariant();

                var storedFileName =
                    $"{Guid.NewGuid():N}" +
                    $"{extension}";

                var physicalPath =
                    GetPhysicalPath(
                        uploadDirectory,
                        storedFileName
                    );

                createdFilePaths.Add(
                    physicalPath
                );

                await using (
                    var stream =
                        new FileStream(
                            physicalPath,
                            FileMode.CreateNew,
                            FileAccess.Write,
                            FileShare.None
                        ))
                {
                    await file.CopyToAsync(
                        stream
                    );
                }

                var attachment =
                    new Attachment
                    {
                        IssueId =
                            issue.Id,

                        OriginalFileName =
                            Path.GetFileName(
                                file.FileName
                            ),

                        StoredFileName =
                            storedFileName,

                        ContentType =
                            file.ContentType,

                        FilePath =
                            $"/uploads/" +
                            $"{storedFileName}"
                    };

                attachments.Add(
                    attachment
                );

                _dbContext
                    .Attachments
                    .Add(
                        attachment
                    );
            }

            await _dbContext
                .SaveChangesAsync();

            await transaction
                .CommitAsync();

            return new CreateIssueResponse
            {
                Id =
                    issue.Id,

                Description =
                    issue.Description,

                ReporterName =
                    issue.ReporterName,

                Status =
                    issue.Status,

                CreatedAt =
                    issue.CreatedAt,

                CompletedAt =
                    issue.CompletedAt,

                ResolutionDescription =
                    issue
                        .ResolutionDescription,

                CancelledAt =
                    issue.CancelledAt,

                CancellationReason =
                    issue
                        .CancellationReason,

                AssignedToUserId =
                    issue
                        .AssignedToUserId,

                AssignedToName =
                    issue
                        .AssignedToName,

                ReceivedFiles =
                    attachments.Count,

                Attachments =
                    attachments
                        .Select(
                            ToAttachmentDto
                        )
                        .ToList()
            };
        }
        catch
        {
            try
            {
                await transaction
                    .RollbackAsync();
            }
            catch
            {
            }

            CleanupCreatedFiles(
                createdFilePaths
            );

            _dbContext
                .ChangeTracker
                .Clear();

            throw;
        }
    }

    public async Task<CommentDto?>
        AddCommentAsync(
            long issueId,
            string text,
            long userId,
            string userName)
    {
        var issue =
            await _dbContext.Issues
                .FindAsync(
                    issueId
                );

        if (issue == null)
        {
            return null;
        }

        if (
            issue.Status ==
                IssueStatuses.Done ||
            issue.Status ==
                IssueStatuses.Cancelled)
        {
            throw new
                InvalidOperationException(
                    "Suljettuun vikailmoitukseen " +
                    "ei voi lisätä kommenttia."
                );
        }

        if (
            string.IsNullOrWhiteSpace(
                text))
        {
            throw new ArgumentException(
                "Kommentti ei voi olla tyhjä."
            );
        }

        var comment =
            new Comment
            {
                IssueId =
                    issueId,

                Text =
                    text.Trim(),

                AuthorUserId =
                    userId,

                AuthorName =
                    userName
            };

        _dbContext.Comments.Add(
            comment
        );

        await _dbContext
            .SaveChangesAsync();

        return new CommentDto
        {
            Id =
                comment.Id,

            Text =
                comment.Text,

            AuthorUserId =
                comment.AuthorUserId,

            AuthorName =
                comment.AuthorName,

            CreatedAt =
                comment.CreatedAt
        };
    }

    public async
        Task<IssueStateDto?>
        StartIssueAsync(
            long id,
            long userId,
            string userName)
    {
        var issue =
            await _dbContext.Issues
                .FindAsync(id);

        if (issue == null)
        {
            return null;
        }

        if (
            issue.Status !=
            IssueStatuses.New)
        {
            throw new
                InvalidOperationException(
                    "Vain uusi vikailmoitus " +
                    "voidaan ottaa työn alle."
                );
        }

        issue.Status =
            IssueStatuses.InProgress;

        issue.AssignedToUserId =
            userId;

        issue.AssignedToName =
            userName;

        _dbContext
            .StatusHistories
            .Add(
                new StatusHistory
                {
                    IssueId =
                        issue.Id,

                    Status =
                        IssueStatuses
                            .InProgress,

                    ChangedByUserId =
                        userId,

                    ChangedByName =
                        userName
                }
            );

        await _dbContext
            .SaveChangesAsync();

        return CreateStateDto(
            issue
        );
    }

    public async
        Task<IssueStateDto?>
        CompleteIssueAsync(
            long id,
            long userId,
            string userName,
            string resolutionDescription)
    {
        var issue =
            await _dbContext.Issues
                .FindAsync(id);

        if (issue == null)
        {
            return null;
        }

        if (
            issue.Status !=
            IssueStatuses.InProgress)
        {
            throw new
                InvalidOperationException(
                    "Vain työn alla oleva " +
                    "vikailmoitus voidaan " +
                    "merkitä valmiiksi."
                );
        }

        if (
            string.IsNullOrWhiteSpace(
                resolutionDescription))
        {
            throw new ArgumentException(
                "Korjauskuvaus on pakollinen."
            );
        }

        issue.Status =
            IssueStatuses.Done;

        issue.CompletedAt =
            DateTime.UtcNow;

        issue.ResolutionDescription =
            resolutionDescription
                .Trim();

        _dbContext
            .StatusHistories
            .Add(
                new StatusHistory
                {
                    IssueId =
                        issue.Id,

                    Status =
                        IssueStatuses.Done,

                    ChangedByUserId =
                        userId,

                    ChangedByName =
                        userName
                }
            );

        await _dbContext
            .SaveChangesAsync();

        return CreateStateDto(
            issue
        );
    }

    public async
        Task<IssueStateDto?>
        CancelIssueAsync(
            long id,
            long userId,
            string userName,
            string cancellationReason)
    {
        var issue =
            await _dbContext.Issues
                .FindAsync(id);

        if (issue == null)
        {
            return null;
        }

        if (
            issue.Status !=
            IssueStatuses.New)
        {
            throw new
                InvalidOperationException(
                    "Vain uusi vikailmoitus " +
                    "voidaan peruuttaa."
                );
        }

        if (
            string.IsNullOrWhiteSpace(
                cancellationReason))
        {
            throw new ArgumentException(
                "Peruutuksen syy on pakollinen."
            );
        }

        issue.Status =
            IssueStatuses.Cancelled;

        issue.CancelledAt =
            DateTime.UtcNow;

        issue.CancellationReason =
            cancellationReason
                .Trim();

        _dbContext
            .StatusHistories
            .Add(
                new StatusHistory
                {
                    IssueId =
                        issue.Id,

                    Status =
                        IssueStatuses
                            .Cancelled,

                    ChangedByUserId =
                        userId,

                    ChangedByName =
                        userName
                }
            );

        await _dbContext
            .SaveChangesAsync();

        return CreateStateDto(
            issue
        );
    }

    private async Task
        ValidateFilesAsync(
            IReadOnlyCollection<
                IFormFile
            > files)
    {
        if (
            files.Count >
            MaxAttachmentCount)
        {
            throw new ArgumentException(
                $"Vikailmoitukseen voi liittää " +
                $"enintään " +
                $"{MaxAttachmentCount} " +
                $"tiedostoa."
            );
        }

        long totalSize = 0;

        foreach (
            var file in files)
        {
            var fileName =
                Path.GetFileName(
                    file.FileName
                );

            if (file.Length <= 0)
            {
                throw new
                    ArgumentException(
                        $"Tiedosto " +
                        $"{fileName} " +
                        $"on tyhjä."
                    );
            }

            totalSize +=
                file.Length;

            if (
                totalSize >
                MaxTotalSizeBytes)
            {
                throw new
                    ArgumentException(
                        "Liitetiedostojen " +
                        "yhteiskoko saa olla " +
                        "enintään 150 Mt."
                    );
            }

            var extension =
                Path.GetExtension(
                    file.FileName
                )
                .ToLowerInvariant();

            if (
                string.IsNullOrWhiteSpace(
                    extension) ||
                !AllowedFileTypes
                    .TryGetValue(
                        extension,
                        out var
                            allowedContentTypes
                    ))
            {
                throw new
                    ArgumentException(
                        $"Tiedostotyyppiä " +
                        $"{extension} " +
                        $"ei sallita."
                    );
            }

            var validContentType =
                allowedContentTypes.Any(
                    allowed =>
                        string.Equals(
                            allowed,
                            file.ContentType,
                            StringComparison
                                .OrdinalIgnoreCase
                        )
                );

            if (!validContentType)
            {
                throw new
                    ArgumentException(
                        $"Tiedoston " +
                        $"{fileName} tyyppi " +
                        $"ei vastaa sallittua " +
                        $"tiedostomuotoa."
                    );
            }

            var isImage =
                file.ContentType
                    .StartsWith(
                        "image/",
                        StringComparison
                            .OrdinalIgnoreCase
                    );

            var isVideo =
                file.ContentType
                    .StartsWith(
                        "video/",
                        StringComparison
                            .OrdinalIgnoreCase
                    );

            if (
                isImage &&
                file.Length >
                MaxImageSizeBytes)
            {
                throw new
                    ArgumentException(
                        $"Kuva {fileName} " +
                        $"on liian suuri. " +
                        $"Kuvan enimmäiskoko " +
                        $"on 10 Mt."
                    );
            }

            if (
                isVideo &&
                file.Length >
                MaxVideoSizeBytes)
            {
                throw new
                    ArgumentException(
                        $"Video {fileName} " +
                        $"on liian suuri. " +
                        $"Videon enimmäiskoko " +
                        $"on 100 Mt."
                    );
            }

            var validSignature =
                await
                    HasValidFileSignatureAsync(
                        file,
                        extension
                    );

            if (!validSignature)
            {
                throw new
                    ArgumentException(
                        $"Tiedoston " +
                        $"{fileName} sisältö " +
                        $"ei vastaa " +
                        $"tiedostopäätettä."
                    );
            }
        }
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

    private static string
        GetPhysicalPath(
            string uploadDirectory,
            string storedFileName)
    {
        if (
            string.IsNullOrWhiteSpace(
                storedFileName) ||
            Path.GetFileName(
                storedFileName) !=
            storedFileName)
        {
            throw new
                InvalidOperationException(
                    "Virheellinen " +
                    "liitetiedoston nimi."
                );
        }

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
            throw new
                InvalidOperationException(
                    "Virheellinen " +
                    "liitetiedoston polku."
                );
        }

        return physicalPath;
    }

    private static async
        Task<bool>
        HasValidFileSignatureAsync(
            IFormFile file,
            string extension)
    {
        var header =
            new byte[64];

        var bytesRead = 0;

        await using var stream =
            file.OpenReadStream();

        while (
            bytesRead <
            header.Length)
        {
            var read =
                await stream.ReadAsync(
                    header.AsMemory(
                        bytesRead,
                        header.Length -
                        bytesRead
                    )
                );

            if (read == 0)
            {
                break;
            }

            bytesRead +=
                read;
        }

        return extension switch
        {
            ".jpg" or ".jpeg" =>
                MatchesBytes(
                    header,
                    bytesRead,
                    0,
                    0xFF,
                    0xD8,
                    0xFF
                ),

            ".png" =>
                MatchesBytes(
                    header,
                    bytesRead,
                    0,
                    0x89,
                    0x50,
                    0x4E,
                    0x47,
                    0x0D,
                    0x0A,
                    0x1A,
                    0x0A
                ),

            ".gif" =>
                MatchesAscii(
                    header,
                    bytesRead,
                    0,
                    "GIF87a"
                ) ||
                MatchesAscii(
                    header,
                    bytesRead,
                    0,
                    "GIF89a"
                ),

            ".webp" =>
                MatchesAscii(
                    header,
                    bytesRead,
                    0,
                    "RIFF"
                ) &&
                MatchesAscii(
                    header,
                    bytesRead,
                    8,
                    "WEBP"
                ),

            ".webm" =>
                MatchesBytes(
                    header,
                    bytesRead,
                    0,
                    0x1A,
                    0x45,
                    0xDF,
                    0xA3
                ),

            ".heic" or ".heif" =>
                IsIsoBaseMediaFile(
                    header,
                    bytesRead
                ) &&
                HasHeifBrand(
                    header,
                    bytesRead
                ),

            ".mp4"
                or ".mov"
                or ".m4v" =>
                IsIsoBaseMediaFile(
                    header,
                    bytesRead
                ),

            _ =>
                false
        };
    }

    private static bool
        IsIsoBaseMediaFile(
            byte[] header,
            int bytesRead)
    {
        return MatchesAscii(
            header,
            bytesRead,
            4,
            "ftyp"
        );
    }

    private static bool HasHeifBrand(
        byte[] header,
        int bytesRead)
    {
        if (bytesRead < 12)
        {
            return false;
        }

        var majorBrand =
            Encoding.ASCII
                .GetString(
                    header,
                    8,
                    4
                );

        if (
            AllowedHeifBrands
                .Contains(
                    majorBrand))
        {
            return true;
        }

        for (
            var offset = 16;
            offset + 4 <=
                bytesRead;
            offset += 4)
        {
            var compatibleBrand =
                Encoding.ASCII
                    .GetString(
                        header,
                        offset,
                        4
                    );

            if (
                AllowedHeifBrands
                    .Contains(
                        compatibleBrand))
            {
                return true;
            }
        }

        return false;
    }

    private static bool
        MatchesAscii(
            byte[] header,
            int bytesRead,
            int offset,
            string expected)
    {
        var expectedBytes =
            Encoding.ASCII
                .GetBytes(
                    expected
                );

        if (
            offset < 0 ||
            bytesRead <
            offset +
            expectedBytes.Length)
        {
            return false;
        }

        return header
            .AsSpan(
                offset,
                expectedBytes.Length
            )
            .SequenceEqual(
                expectedBytes
            );
    }

    private static bool
        MatchesBytes(
            byte[] header,
            int bytesRead,
            int offset,
            params byte[] expected)
    {
        if (
            offset < 0 ||
            bytesRead <
            offset +
            expected.Length)
        {
            return false;
        }

        return header
            .AsSpan(
                offset,
                expected.Length
            )
            .SequenceEqual(
                expected
            );
    }

    private static void
        CleanupCreatedFiles(
            IEnumerable<string>
                filePaths)
    {
        foreach (
            var filePath
            in filePaths)
        {
            try
            {
                if (
                    File.Exists(
                        filePath))
                {
                    File.Delete(
                        filePath
                    );
                }
            }
            catch
            {
            }
        }
    }

    private static IssueDto
        ToIssueDto(
            Issue issue,
            IEnumerable<Attachment>?
                attachments = null,
            IEnumerable<Comment>?
                comments = null,
            IEnumerable<StatusHistory>?
                statusHistory = null)
    {
        return new IssueDto
        {
            Id =
                issue.Id,

            Description =
                issue.Description,

            ReporterName =
                issue.ReporterName,

            Status =
                issue.Status,

            CreatedAt =
                issue.CreatedAt,

            CompletedAt =
                issue.CompletedAt,

            ResolutionDescription =
                issue
                    .ResolutionDescription,

            CancelledAt =
                issue.CancelledAt,

            CancellationReason =
                issue
                    .CancellationReason,

            AssignedToUserId =
                issue.AssignedToUserId,

            AssignedToName =
                issue.AssignedToName,

            Attachments =
                attachments?
                    .Select(
                        ToAttachmentDto
                    )
                    .ToList()
                ?? [],

            Comments =
                comments?
                    .Select(
                        comment =>
                            new CommentDto
                            {
                                Id =
                                    comment.Id,

                                Text =
                                    comment.Text,

                                AuthorUserId =
                                    comment
                                        .AuthorUserId,

                                AuthorName =
                                    comment
                                        .AuthorName,

                                CreatedAt =
                                    comment
                                        .CreatedAt
                            }
                    )
                    .ToList()
                ?? [],

            StatusHistory =
                statusHistory?
                    .Select(
                        history =>
                            new StatusHistoryDto
                            {
                                Id =
                                    history.Id,

                                Status =
                                    history.Status,

                                ChangedByUserId =
                                    history
                                        .ChangedByUserId,

                                ChangedByName =
                                    history
                                        .ChangedByName,

                                ChangedAt =
                                    history
                                        .ChangedAt
                            }
                    )
                    .ToList()
                ?? []
        };
    }

    private static AttachmentDto
        ToAttachmentDto(
            Attachment attachment)
    {
        return new AttachmentDto
        {
            Id =
                attachment.Id,

            OriginalFileName =
                attachment
                    .OriginalFileName,

            ContentType =
                attachment.ContentType,

            FilePath =
                attachment.FilePath
        };
    }

    private static IssueStateDto
        CreateStateDto(
            Issue issue)
    {
        return new IssueStateDto
        {
            Id =
                issue.Id,

            Description =
                issue.Description,

            ReporterName =
                issue.ReporterName,

            Status =
                issue.Status,

            CreatedAt =
                issue.CreatedAt,

            CompletedAt =
                issue.CompletedAt,

            ResolutionDescription =
                issue
                    .ResolutionDescription,

            CancelledAt =
                issue.CancelledAt,

            CancellationReason =
                issue
                    .CancellationReason,

            AssignedToUserId =
                issue.AssignedToUserId,

            AssignedToName =
                issue.AssignedToName
        };
    }
}