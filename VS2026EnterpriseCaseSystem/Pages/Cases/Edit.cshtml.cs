using Hangfire;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;
using VS2026EnterpriseCaseSystem.Jobs;
using VS2026EnterpriseCaseSystem.Models;
using VS2026EnterpriseCaseSystem.Services;

namespace VS2026EnterpriseCaseSystem.Pages.Cases;

[Authorize(Policy = "AgentOrHigher")]
public class EditModel : PageModel
{
    private readonly ICaseService _caseService;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IBackgroundJobClient _backgroundJobClient;

    public EditModel(ICaseService caseService, UserManager<ApplicationUser> userManager, IBackgroundJobClient backgroundJobClient)
    {
        _caseService = caseService;
        _userManager = userManager;
        _backgroundJobClient = backgroundJobClient;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public SelectList? Users { get; set; }

    public class InputModel
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        [Required]
        public CaseStatus Status { get; set; }

        [Required]
        public CasePriority Priority { get; set; }

        [StringLength(100)]
        public string? Category { get; set; }

        public string? AssignedToId { get; set; }
    }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var caseModel = await _caseService.GetCaseByIdAsync(id);
        if (caseModel == null)
        {
            return NotFound();
        }

        Input = new InputModel
        {
            Id = caseModel.Id,
            Title = caseModel.Title,
            Description = caseModel.Description,
            Status = caseModel.Status,
            Priority = caseModel.Priority,
            Category = caseModel.Category,
            AssignedToId = caseModel.AssignedToId
        };

        await LoadUsersAsync();

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            await LoadUsersAsync();
            return Page();
        }

        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return RedirectToPage("/Account/Login");
        }

        var existingCase = await _caseService.GetCaseByIdAsync(Input.Id);
        if (existingCase == null)
        {
            return NotFound();
        }

        var oldAssignedToId = existingCase.AssignedToId;
        var oldStatus = existingCase.Status;

        var caseModel = new Case
        {
            Id = Input.Id,
            Title = Input.Title,
            Description = Input.Description,
            Status = Input.Status,
            Priority = Input.Priority,
            Category = Input.Category
        };

        var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
        await _caseService.UpdateCaseAsync(caseModel, user.Id, ipAddress);

        // Handle assignment change
        if (oldAssignedToId != Input.AssignedToId && !string.IsNullOrEmpty(Input.AssignedToId))
        {
            await _caseService.AssignCaseAsync(Input.Id, Input.AssignedToId, user.Id, ipAddress);

            var assignedUser = await _userManager.FindByIdAsync(Input.AssignedToId);
            if (assignedUser?.Email != null)
            {
                _backgroundJobClient.Enqueue<EmailNotificationJob>(job =>
                    job.SendCaseAssignedEmail(assignedUser.Email, user.FullName, Input.Id, Input.Title));
            }
        }

        // Handle status change notification
        if (oldStatus != Input.Status && existingCase.CreatedBy.Email != null)
        {
            _backgroundJobClient.Enqueue<EmailNotificationJob>(job =>
                job.SendCaseStatusChangedEmail(existingCase.CreatedBy.Email, Input.Id, Input.Title, Input.Status.ToString()));
        }

        return RedirectToPage("./Details", new { id = Input.Id });
    }

    private async Task LoadUsersAsync()
    {
        var users = await _userManager.GetUsersInRoleAsync("Agent");
        var managers = await _userManager.GetUsersInRoleAsync("Manager");
        var admins = await _userManager.GetUsersInRoleAsync("Admin");

        var allUsers = users.Union(managers).Union(admins)
            .OrderBy(u => u.FullName)
            .ToList();

        Users = new SelectList(allUsers, "Id", "FullName");
    }
}
