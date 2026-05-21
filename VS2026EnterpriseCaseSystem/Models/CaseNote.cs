using System.ComponentModel.DataAnnotations;

namespace VS2026EnterpriseCaseSystem.Models;

public class CaseNote
{
    public int Id { get; set; }

    public int CaseId { get; set; }

    [Required]
    public string Content { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Required]
    public string CreatedById { get; set; } = string.Empty;

    public bool IsInternal { get; set; } = false;

    // Navigation properties
    public virtual Case Case { get; set; } = null!;
    public virtual ApplicationUser CreatedBy { get; set; } = null!;
}
