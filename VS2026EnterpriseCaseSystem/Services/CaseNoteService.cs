using Microsoft.EntityFrameworkCore;
using VS2026EnterpriseCaseSystem.Data;
using VS2026EnterpriseCaseSystem.Models;

namespace VS2026EnterpriseCaseSystem.Services;

public class CaseNoteService : ICaseNoteService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<CaseNoteService> _logger;

    public CaseNoteService(ApplicationDbContext context, ILogger<CaseNoteService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<IEnumerable<CaseNote>> GetCaseNotesAsync(int caseId)
    {
        return await _context.CaseNotes
            .Include(cn => cn.CreatedBy)
            .Where(cn => cn.CaseId == caseId)
            .OrderByDescending(cn => cn.CreatedAt)
            .ToListAsync();
    }

    public async Task<CaseNote> AddNoteAsync(int caseId, string content, string userId, bool isInternal = false)
    {
        var note = new CaseNote
        {
            CaseId = caseId,
            Content = content,
            CreatedById = userId,
            CreatedAt = DateTime.UtcNow,
            IsInternal = isInternal
        };

        _context.CaseNotes.Add(note);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Note added to case {CaseId} by user {UserId}", caseId, userId);

        return note;
    }

    public async Task<bool> DeleteNoteAsync(int noteId, string userId)
    {
        var note = await _context.CaseNotes.FindAsync(noteId);
        if (note == null || note.CreatedById != userId)
            return false;

        _context.CaseNotes.Remove(note);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Note {NoteId} deleted by user {UserId}", noteId, userId);

        return true;
    }
}
