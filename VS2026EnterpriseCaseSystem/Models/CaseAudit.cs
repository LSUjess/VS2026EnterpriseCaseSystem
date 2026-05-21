using System.ComponentModel.DataAnnotations;

namespace VS2026EnterpriseCaseSystem.Models;

public class CaseAudit
{
    public int Id { get; set; }

    public int CaseId { get; set; }

    [Required]
    [StringLength(100)]
    public string Action { get; set; } = string.Empty;

    [Required]
    public string Changes { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Required]
    public string CreatedById { get; set; } = string.Empty;

    public string? IpAddress { get; set; }

    // Navigation properties
    public virtual Case Case { get; set; } = null!;
    public virtual ApplicationUser CreatedBy { get; set; } = null!;
}
