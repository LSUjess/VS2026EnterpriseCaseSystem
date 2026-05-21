namespace VS2026EnterpriseCaseSystem.Services;

public interface IEmailService
{
    Task SendCaseAssignedEmailAsync(string toEmail, string assignedByName, int caseId, string caseTitle);
    Task SendCaseStatusChangedEmailAsync(string toEmail, int caseId, string caseTitle, string newStatus);
    Task SendNewNoteEmailAsync(string toEmail, int caseId, string caseTitle, string noteContent, string noteAuthor);
}
