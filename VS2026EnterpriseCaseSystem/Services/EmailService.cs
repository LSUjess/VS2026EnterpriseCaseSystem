namespace VS2026EnterpriseCaseSystem.Services;

public class EmailService : IEmailService
{
    private readonly ILogger<EmailService> _logger;
    private readonly IConfiguration _configuration;

    public EmailService(ILogger<EmailService> logger, IConfiguration configuration)
    {
        _logger = logger;
        _configuration = configuration;
    }

    public async Task SendCaseAssignedEmailAsync(string toEmail, string assignedByName, int caseId, string caseTitle)
    {
        // In a real application, you would use an email service like SendGrid, AWS SES, etc.
        // For now, we'll just log the email
        var subject = $"Case #{caseId} has been assigned to you";
        var body = $"Hello,\n\n{assignedByName} has assigned case #{caseId} '{caseTitle}' to you.\n\nPlease log in to the system to view details.";

        _logger.LogInformation("Email sent to {Email}: {Subject}", toEmail, subject);
        await Task.CompletedTask;
    }

    public async Task SendCaseStatusChangedEmailAsync(string toEmail, int caseId, string caseTitle, string newStatus)
    {
        var subject = $"Case #{caseId} status changed to {newStatus}";
        var body = $"Hello,\n\nThe status of case #{caseId} '{caseTitle}' has been changed to {newStatus}.\n\nPlease log in to the system to view details.";

        _logger.LogInformation("Email sent to {Email}: {Subject}", toEmail, subject);
        await Task.CompletedTask;
    }

    public async Task SendNewNoteEmailAsync(string toEmail, int caseId, string caseTitle, string noteContent, string noteAuthor)
    {
        var subject = $"New note added to case #{caseId}";
        var body = $"Hello,\n\n{noteAuthor} has added a new note to case #{caseId} '{caseTitle}':\n\n{noteContent}\n\nPlease log in to the system to view details.";

        _logger.LogInformation("Email sent to {Email}: {Subject}", toEmail, subject);
        await Task.CompletedTask;
    }
}
