using Hangfire;
using VS2026EnterpriseCaseSystem.Services;

namespace VS2026EnterpriseCaseSystem.Jobs;

public class EmailNotificationJob
{
    private readonly IEmailService _emailService;
    private readonly ILogger<EmailNotificationJob> _logger;

    public EmailNotificationJob(IEmailService emailService, ILogger<EmailNotificationJob> logger)
    {
        _emailService = emailService;
        _logger = logger;
    }

    [Queue("emails")]
    public async Task SendCaseAssignedEmail(string toEmail, string assignedByName, int caseId, string caseTitle)
    {
        try
        {
            await _emailService.SendCaseAssignedEmailAsync(toEmail, assignedByName, caseId, caseTitle);
            _logger.LogInformation("Case assigned email sent successfully to {Email}", toEmail);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send case assigned email to {Email}", toEmail);
            throw;
        }
    }

    [Queue("emails")]
    public async Task SendCaseStatusChangedEmail(string toEmail, int caseId, string caseTitle, string newStatus)
    {
        try
        {
            await _emailService.SendCaseStatusChangedEmailAsync(toEmail, caseId, caseTitle, newStatus);
            _logger.LogInformation("Case status changed email sent successfully to {Email}", toEmail);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send case status changed email to {Email}", toEmail);
            throw;
        }
    }

    [Queue("emails")]
    public async Task SendNewNoteEmail(string toEmail, int caseId, string caseTitle, string noteContent, string noteAuthor)
    {
        try
        {
            await _emailService.SendNewNoteEmailAsync(toEmail, caseId, caseTitle, noteContent, noteAuthor);
            _logger.LogInformation("New note email sent successfully to {Email}", toEmail);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send new note email to {Email}", toEmail);
            throw;
        }
    }
}
