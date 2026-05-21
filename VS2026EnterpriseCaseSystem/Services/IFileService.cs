using VS2026EnterpriseCaseSystem.Models;

namespace VS2026EnterpriseCaseSystem.Services;

public interface IFileService
{
    Task<CaseAttachment> SaveFileAsync(int caseId, IFormFile file, string userId);
    Task<bool> DeleteFileAsync(int attachmentId, string userId);
    Task<(byte[] FileData, string ContentType, string FileName)?> GetFileAsync(int attachmentId);
    Task<IEnumerable<CaseAttachment>> GetCaseAttachmentsAsync(int caseId);
}
