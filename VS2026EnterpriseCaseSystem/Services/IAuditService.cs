using VS2026EnterpriseCaseSystem.Models;

namespace VS2026EnterpriseCaseSystem.Services;

public interface IAuditService
{
    Task LogAuditAsync(int caseId, string action, string changes, string userId, string? ipAddress = null);
    Task<IEnumerable<CaseAudit>> GetAuditHistoryAsync(int caseId);
}
