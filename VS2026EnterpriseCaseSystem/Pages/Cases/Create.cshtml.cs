using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using VS2026EnterpriseCaseSystem.Models;
using VS2026EnterpriseCaseSystem.Services;

namespace VS2026EnterpriseCaseSystem.Pages.Cases;

[Authorize]
public class CreateModel : PageModel
{
    private readonly ICaseService _caseService;
    private readonly UserManager<ApplicationUser> _userManager;

    public CreateModel(ICaseService caseService, UserManager<ApplicationUser> userManager)
    {
        _caseService = caseService;
        _userManager = userManager;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public class InputModel
    {
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        [Required]
        public CasePriority Priority { get; set; } = CasePriority.Medium;

        [StringLength(100)]
        public string? Category { get; set; }
    }

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return RedirectToPage("/Account/Login");
        }

        var caseModel = new Case
        {
            Title = Input.Title,
            Description = Input.Description,
            Priority = Input.Priority,
            Category = Input.Category,
            Status = CaseStatus.New
        };

        await _caseService.CreateCaseAsync(caseModel, user.Id);

        return RedirectToPage("./Index");
    }
}
