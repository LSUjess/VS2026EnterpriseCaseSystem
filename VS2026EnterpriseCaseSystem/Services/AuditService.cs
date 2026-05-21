using Microsoft.EntityFrameworkCore;
using VS2026EnterpriseCaseSystem.Data;
using VS2026EnterpriseCaseSystem.Models;

namespace VS2026EnterpriseCaseSystem.Services;

public class AuditService : IAuditService
{
    private readonly ApplicationDbContext _context;

    public AuditService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task LogAuditAsync(int caseId, string action, string changes, string userId, string? ipAddress = null)
    {
        var audit = new CaseAudit
        {
            CaseId = caseId,
            Action = action,
            Changes = changes,
            CreatedById = userId,
            CreatedAt = DateTime.UtcNow,
            IpAddress = ipAddress
        };

        _context.CaseAudits.Add(audit);
        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<CaseAudit>> GetAuditHistoryAsync(int caseId)
    {
        return await _context.CaseAudits
            .Include(ca => ca.CreatedBy)
            .Where(ca => ca.CaseId == caseId)
            .OrderByDescending(ca => ca.CreatedAt)
            .ToListAsync();
    }
}
