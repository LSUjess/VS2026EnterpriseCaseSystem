using Microsoft.EntityFrameworkCore;
using VS2026EnterpriseCaseSystem.Data;
using VS2026EnterpriseCaseSystem.Models;

namespace VS2026EnterpriseCaseSystem.Services;

public class FileService : IFileService
{
    private readonly ApplicationDbContext _context;
    private readonly IWebHostEnvironment _environment;
    private readonly ILogger<FileService> _logger;
    private const string UploadFolder = "uploads";

    public FileService(ApplicationDbContext context, IWebHostEnvironment environment, ILogger<FileService> logger)
    {
        _context = context;
        _environment = environment;
        _logger = logger;
    }

    public async Task<CaseAttachment> SaveFileAsync(int caseId, IFormFile file, string userId)
    {
        if (file == null || file.Length == 0)
            throw new ArgumentException("File is empty");

        var uploadsPath = Path.Combine(_environment.WebRootPath, UploadFolder);
        if (!Directory.Exists(uploadsPath))
            Directory.CreateDirectory(uploadsPath);

        var uniqueFileName = $"{Guid.NewGuid()}_{file.FileName}";
        var filePath = Path.Combine(uploadsPath, uniqueFileName);

        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        var attachment = new CaseAttachment
        {
            CaseId = caseId,
            FileName = file.FileName,
            FilePath = uniqueFileName,
            ContentType = file.ContentType,
            FileSize = file.Length,
            UploadedById = userId,
            UploadedAt = DateTime.UtcNow
        };

        _context.CaseAttachments.Add(attachment);
        await _context.SaveChangesAsync();

        _logger.LogInformation("File {FileName} uploaded for case {CaseId} by user {UserId}", file.FileName, caseId, userId);

        return attachment;
    }

    public async Task<bool> DeleteFileAsync(int attachmentId, string userId)
    {
        var attachment = await _context.CaseAttachments.FindAsync(attachmentId);
        if (attachment == null)
            return false;

        var filePath = Path.Combine(_environment.WebRootPath, UploadFolder, attachment.FilePath);
        if (File.Exists(filePath))
        {
            File.Delete(filePath);
        }

        _context.CaseAttachments.Remove(attachment);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Attachment {AttachmentId} deleted by user {UserId}", attachmentId, userId);

        return true;
    }

    public async Task<(byte[] FileData, string ContentType, string FileName)?> GetFileAsync(int attachmentId)
    {
        var attachment = await _context.CaseAttachments.FindAsync(attachmentId);
        if (attachment == null)
            return null;

        var filePath = Path.Combine(_environment.WebRootPath, UploadFolder, attachment.FilePath);
        if (!File.Exists(filePath))
            return null;

        var fileData = await File.ReadAllBytesAsync(filePath);
        return (fileData, attachment.ContentType ?? "application/octet-stream", attachment.FileName);
    }

    public async Task<IEnumerable<CaseAttachment>> GetCaseAttachmentsAsync(int caseId)
    {
        return await _context.CaseAttachments
            .Include(ca => ca.UploadedBy)
            .Where(ca => ca.CaseId == caseId)
            .OrderByDescending(ca => ca.UploadedAt)
            .ToListAsync();
    }
}
