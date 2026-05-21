using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using VS2026EnterpriseCaseSystem.Data;
using VS2026EnterpriseCaseSystem.Models;

namespace VS2026EnterpriseCaseSystem.Services;

public class CaseService : ICaseService
{
    private readonly ApplicationDbContext _context;
    private readonly IAuditService _auditService;
    private readonly ILogger<CaseService> _logger;

    public CaseService(ApplicationDbContext context, IAuditService auditService, ILogger<CaseService> logger)
    {
        _context = context;
        _auditService = auditService;
        _logger = logger;
    }

    public async Task<IEnumerable<Case>> GetAllCasesAsync()
    {
        return await _context.Cases
            .Include(c => c.CreatedBy)
            .Include(c => c.AssignedTo)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<Case>> GetUserCasesAsync(string userId)
    {
        return await _context.Cases
            .Include(c => c.CreatedBy)
            .Include(c => c.AssignedTo)
            .Where(c => c.CreatedById == userId || c.AssignedToId == userId)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<Case>> SearchCasesAsync(string? searchTerm, CaseStatus? status, CasePriority? priority, string? assignedToId)
    {
        var query = _context.Cases
            .Include(c => c.CreatedBy)
            .Include(c => c.AssignedTo)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            query = query.Where(c => c.Title.Contains(searchTerm) || c.Description.Contains(searchTerm));
        }

        if (status.HasValue)
        {
            query = query.Where(c => c.Status == status.Value);
        }

        if (priority.HasValue)
        {
            query = query.Where(c => c.Priority == priority.Value);
        }

        if (!string.IsNullOrWhiteSpace(assignedToId))
        {
            query = query.Where(c => c.AssignedToId == assignedToId);
        }

        return await query.OrderByDescending(c => c.CreatedAt).ToListAsync();
    }

    public async Task<Case?> GetCaseByIdAsync(int id)
    {
        return await _context.Cases
            .Include(c => c.CreatedBy)
            .Include(c => c.AssignedTo)
            .Include(c => c.Notes.OrderByDescending(n => n.CreatedAt))
                .ThenInclude(n => n.CreatedBy)
            .Include(c => c.Attachments.OrderByDescending(a => a.UploadedAt))
                .ThenInclude(a => a.UploadedBy)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<Case> CreateCaseAsync(Case caseModel, string userId)
    {
        caseModel.CreatedById = userId;
        caseModel.CreatedAt = DateTime.UtcNow;

        _context.Cases.Add(caseModel);
        await _context.SaveChangesAsync();

        await _auditService.LogAuditAsync(caseModel.Id, "Created", "Case created", userId);

        _logger.LogInformation("Case {CaseId} created by user {UserId}", caseModel.Id, userId);

        return caseModel;
    }

    public async Task<bool> UpdateCaseAsync(Case caseModel, string userId, string? ipAddress = null)
    {
        var existingCase = await _context.Cases.FindAsync(caseModel.Id);
        if (existingCase == null)
            return false;

        var changes = new Dictionary<string, object>();

        if (existingCase.Title != caseModel.Title)
            changes["Title"] = new { Old = existingCase.Title, New = caseModel.Title };

        if (existingCase.Description != caseModel.Description)
            changes["Description"] = new { Old = existingCase.Description, New = caseModel.Description };

        if (existingCase.Status != caseModel.Status)
            changes["Status"] = new { Old = existingCase.Status.ToString(), New = caseModel.Status.ToString() };

        if (existingCase.Priority != caseModel.Priority)
            changes["Priority"] = new { Old = existingCase.Priority.ToString(), New = caseModel.Priority.ToString() };

        if (existingCase.Category != caseModel.Category)
            changes["Category"] = new { Old = existingCase.Category, New = caseModel.Category };

        existingCase.Title = caseModel.Title;
        existingCase.Description = caseModel.Description;
        existingCase.Status = caseModel.Status;
        existingCase.Priority = caseModel.Priority;
        existingCase.Category = caseModel.Category;
        existingCase.UpdatedAt = DateTime.UtcNow;

        if (caseModel.Status == CaseStatus.Resolved && existingCase.ResolvedAt == null)
            existingCase.ResolvedAt = DateTime.UtcNow;

        if (caseModel.Status == CaseStatus.Closed && existingCase.ClosedAt == null)
            existingCase.ClosedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        if (changes.Any())
        {
            await _auditService.LogAuditAsync(caseModel.Id, "Updated", JsonSerializer.Serialize(changes), userId, ipAddress);
        }

        _logger.LogInformation("Case {CaseId} updated by user {UserId}", caseModel.Id, userId);

        return true;
    }

    public async Task<bool> DeleteCaseAsync(int id, string userId)
    {
        var caseModel = await _context.Cases.FindAsync(id);
        if (caseModel == null)
            return false;

        _context.Cases.Remove(caseModel);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Case {CaseId} deleted by user {UserId}", id, userId);

        return true;
    }

    public async Task<bool> AssignCaseAsync(int caseId, string assignedToId, string userId, string? ipAddress = null)
    {
        var caseModel = await _context.Cases.FindAsync(caseId);
        if (caseModel == null)
            return false;

        var oldAssignee = caseModel.AssignedToId;
        caseModel.AssignedToId = assignedToId;
        caseModel.UpdatedAt = DateTime.UtcNow;

        if (caseModel.Status == CaseStatus.New)
            caseModel.Status = CaseStatus.Open;

        await _context.SaveChangesAsync();

        var changes = JsonSerializer.Serialize(new { Old = oldAssignee, New = assignedToId });
        await _auditService.LogAuditAsync(caseId, "Assigned", changes, userId, ipAddress);

        _logger.LogInformation("Case {CaseId} assigned to {AssignedToId} by user {UserId}", caseId, assignedToId, userId);

        return true;
    }

    public async Task<bool> UpdateCaseStatusAsync(int caseId, CaseStatus status, string userId, string? ipAddress = null)
    {
        var caseModel = await _context.Cases.FindAsync(caseId);
        if (caseModel == null)
            return false;

        var oldStatus = caseModel.Status;
        caseModel.Status = status;
        caseModel.UpdatedAt = DateTime.UtcNow;

        if (status == CaseStatus.Resolved && caseModel.ResolvedAt == null)
            caseModel.ResolvedAt = DateTime.UtcNow;

        if (status == CaseStatus.Closed && caseModel.ClosedAt == null)
            caseModel.ClosedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        var changes = JsonSerializer.Serialize(new { Old = oldStatus.ToString(), New = status.ToString() });
        await _auditService.LogAuditAsync(caseId, "Status Changed", changes, userId, ipAddress);

        _logger.LogInformation("Case {CaseId} status changed from {OldStatus} to {NewStatus} by user {UserId}", 
            caseId, oldStatus, status, userId);

        return true;
    }

    public async Task<IEnumerable<CaseAudit>> GetCaseAuditHistoryAsync(int caseId)
    {
        return await _context.CaseAudits
            .Include(ca => ca.CreatedBy)
            .Where(ca => ca.CaseId == caseId)
            .OrderByDescending(ca => ca.CreatedAt)
            .ToListAsync();
    }
}
