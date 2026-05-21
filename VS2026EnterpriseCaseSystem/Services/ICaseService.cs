using VS2026EnterpriseCaseSystem.Models;

namespace VS2026EnterpriseCaseSystem.Services;

public interface ICaseService
{
    Task<IEnumerable<Case>> GetAllCasesAsync();
    Task<IEnumerable<Case>> GetUserCasesAsync(string userId);
    Task<IEnumerable<Case>> SearchCasesAsync(string? searchTerm, CaseStatus? status, CasePriority? priority, string? assignedToId);
    Task<Case?> GetCaseByIdAsync(int id);
    Task<Case> CreateCaseAsync(Case caseModel, string userId);
    Task<bool> UpdateCaseAsync(Case caseModel, string userId, string? ipAddress = null);
    Task<bool> DeleteCaseAsync(int id, string userId);
    Task<bool> AssignCaseAsync(int caseId, string assignedToId, string userId, string? ipAddress = null);
    Task<bool> UpdateCaseStatusAsync(int caseId, CaseStatus status, string userId, string? ipAddress = null);
    Task<IEnumerable<CaseAudit>> GetCaseAuditHistoryAsync(int caseId);
}
