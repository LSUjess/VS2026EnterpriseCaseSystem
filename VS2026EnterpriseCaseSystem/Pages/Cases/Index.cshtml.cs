using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using VS2026EnterpriseCaseSystem.Models;
using VS2026EnterpriseCaseSystem.Services;

namespace VS2026EnterpriseCaseSystem.Pages.Cases;

[Authorize]
public class IndexModel : PageModel
{
    private readonly ICaseService _caseService;

    public IndexModel(ICaseService caseService)
    {
        _caseService = caseService;
    }

    public IEnumerable<Case> Cases { get; set; } = new List<Case>();

    [BindProperty(SupportsGet = true)]
    public string? SearchTerm { get; set; }

    [BindProperty(SupportsGet = true)]
    public CaseStatus? StatusFilter { get; set; }

    [BindProperty(SupportsGet = true)]
    public CasePriority? PriorityFilter { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? AssignedToFilter { get; set; }

    public async Task OnGetAsync()
    {
        if (!string.IsNullOrEmpty(SearchTerm) || StatusFilter.HasValue || PriorityFilter.HasValue || !string.IsNullOrEmpty(AssignedToFilter))
        {
            Cases = await _caseService.SearchCasesAsync(SearchTerm, StatusFilter, PriorityFilter, AssignedToFilter);
        }
        else
        {
            Cases = await _caseService.GetAllCasesAsync();
        }
    }
}
