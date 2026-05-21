using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using VS2026EnterpriseCaseSystem.Data;
using VS2026EnterpriseCaseSystem.Models;

namespace VS2026EnterpriseCaseSystem.Pages;

[Authorize]
public class DashboardModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public DashboardModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public int TotalCases { get; set; }
    public int OpenCases { get; set; }
    public int InProgressCases { get; set; }
    public int ResolvedCases { get; set; }
    public int ClosedCases { get; set; }
    public int CriticalCases { get; set; }
    public int HighPriorityCases { get; set; }
    public int UnassignedCases { get; set; }

    public Dictionary<string, int> CasesByStatus { get; set; } = new();
    public Dictionary<string, int> CasesByPriority { get; set; } = new();
    public Dictionary<string, int> CasesByCategory { get; set; } = new();
    public List<UserCaseStats> TopAgents { get; set; } = new();
    public List<Case> RecentCases { get; set; } = new();

    public async Task OnGetAsync()
    {
        TotalCases = await _context.Cases.CountAsync();
        OpenCases = await _context.Cases.CountAsync(c => c.Status == CaseStatus.Open);
        InProgressCases = await _context.Cases.CountAsync(c => c.Status == CaseStatus.InProgress);
        ResolvedCases = await _context.Cases.CountAsync(c => c.Status == CaseStatus.Resolved);
        ClosedCases = await _context.Cases.CountAsync(c => c.Status == CaseStatus.Closed);
        CriticalCases = await _context.Cases.CountAsync(c => c.Priority == CasePriority.Critical);
        HighPriorityCases = await _context.Cases.CountAsync(c => c.Priority == CasePriority.High);
        UnassignedCases = await _context.Cases.CountAsync(c => c.AssignedToId == null);

        // Cases by status
        CasesByStatus = await _context.Cases
            .GroupBy(c => c.Status)
            .Select(g => new { Status = g.Key.ToString(), Count = g.Count() })
            .ToDictionaryAsync(x => x.Status, x => x.Count);

        // Cases by priority
        CasesByPriority = await _context.Cases
            .GroupBy(c => c.Priority)
            .Select(g => new { Priority = g.Key.ToString(), Count = g.Count() })
            .ToDictionaryAsync(x => x.Priority, x => x.Count);

        // Cases by category
        CasesByCategory = await _context.Cases
            .Where(c => c.Category != null)
            .GroupBy(c => c.Category!)
            .Select(g => new { Category = g.Key, Count = g.Count() })
            .Take(10)
            .ToDictionaryAsync(x => x.Category, x => x.Count);

        // Top agents by assigned cases
        TopAgents = await _context.Cases
            .Where(c => c.AssignedToId != null)
            .GroupBy(c => new { c.AssignedToId, c.AssignedTo!.FirstName, c.AssignedTo.LastName })
            .Select(g => new UserCaseStats
            {
                UserId = g.Key.AssignedToId!,
                UserName = $"{g.Key.FirstName} {g.Key.LastName}",
                TotalCases = g.Count(),
                OpenCases = g.Count(c => c.Status == CaseStatus.Open || c.Status == CaseStatus.InProgress),
                ResolvedCases = g.Count(c => c.Status == CaseStatus.Resolved || c.Status == CaseStatus.Closed)
            })
            .OrderByDescending(x => x.TotalCases)
            .Take(5)
            .ToListAsync();

        // Recent cases
        RecentCases = await _context.Cases
            .Include(c => c.CreatedBy)
            .Include(c => c.AssignedTo)
            .OrderByDescending(c => c.CreatedAt)
            .Take(10)
            .ToListAsync();
    }

    public class UserCaseStats
    {
        public string UserId { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public int TotalCases { get; set; }
        public int OpenCases { get; set; }
        public int ResolvedCases { get; set; }
    }
}
