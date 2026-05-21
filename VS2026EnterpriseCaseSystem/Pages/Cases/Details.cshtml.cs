using Hangfire;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using VS2026EnterpriseCaseSystem.Jobs;
using VS2026EnterpriseCaseSystem.Models;
using VS2026EnterpriseCaseSystem.Services;

namespace VS2026EnterpriseCaseSystem.Pages.Cases;

[Authorize]
public class DetailsModel : PageModel
{
    private readonly ICaseService _caseService;
    private readonly ICaseNoteService _noteService;
    private readonly IFileService _fileService;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IBackgroundJobClient _backgroundJobClient;

    public DetailsModel(
        ICaseService caseService,
        ICaseNoteService noteService,
        IFileService fileService,
        UserManager<ApplicationUser> userManager,
        IBackgroundJobClient backgroundJobClient)
    {
        _caseService = caseService;
        _noteService = noteService;
        _fileService = fileService;
        _userManager = userManager;
        _backgroundJobClient = backgroundJobClient;
    }

    public Case Case { get; set; } = null!;
    public IEnumerable<CaseAudit> AuditHistory { get; set; } = new List<CaseAudit>();

    [BindProperty]
    public string NoteContent { get; set; } = string.Empty;

    [BindProperty]
    public bool IsInternalNote { get; set; }

    [BindProperty]
    public IFormFile? Attachment { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var caseResult = await _caseService.GetCaseByIdAsync(id);
        if (caseResult == null)
        {
            return NotFound();
        }

        Case = caseResult;
        AuditHistory = await _caseService.GetCaseAuditHistoryAsync(id);

        return Page();
    }

    public async Task<IActionResult> OnPostAddNoteAsync(int id)
    {
        if (string.IsNullOrWhiteSpace(NoteContent))
        {
            ModelState.AddModelError(string.Empty, "Note content is required.");
            return await OnGetAsync(id);
        }

        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return RedirectToPage("/Account/Login");
        }

        await _noteService.AddNoteAsync(id, NoteContent, user.Id, IsInternalNote);

        // Send email notification in background
        var caseResult = await _caseService.GetCaseByIdAsync(id);
        if (caseResult?.AssignedTo != null && caseResult.AssignedTo.Id != user.Id)
        {
            _backgroundJobClient.Enqueue<EmailNotificationJob>(job =>
                job.SendNewNoteEmail(caseResult.AssignedTo.Email!, id, caseResult.Title, NoteContent, user.FullName));
        }
        Case = caseResult!;

        return RedirectToPage(new { id });
    }

    public async Task<IActionResult> OnPostUploadFileAsync(int id)
    {
        if (Attachment == null)
        {
            ModelState.AddModelError(string.Empty, "Please select a file to upload.");
            return await OnGetAsync(id);
        }

        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return RedirectToPage("/Account/Login");
        }

        await _fileService.SaveFileAsync(id, Attachment, user.Id);

        return RedirectToPage(new { id });
    }

    public async Task<IActionResult> OnPostDeleteFileAsync(int id, int attachmentId)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return RedirectToPage("/Account/Login");
        }

        await _fileService.DeleteFileAsync(attachmentId, user.Id);

        return RedirectToPage(new { id });
    }
}
