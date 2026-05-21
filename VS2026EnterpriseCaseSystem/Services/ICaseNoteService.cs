using VS2026EnterpriseCaseSystem.Models;

namespace VS2026EnterpriseCaseSystem.Services;

public interface ICaseNoteService
{
    Task<IEnumerable<CaseNote>> GetCaseNotesAsync(int caseId);
    Task<CaseNote> AddNoteAsync(int caseId, string content, string userId, bool isInternal = false);
    Task<bool> DeleteNoteAsync(int noteId, string userId);
}
