using System.ComponentModel.DataAnnotations;

namespace VS2026EnterpriseCaseSystem.Models;

public class Case
{
    public int Id { get; set; }

    [Required]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;

    [Required]
    public CaseStatus Status { get; set; } = CaseStatus.New;

    [Required]
    public CasePriority Priority { get; set; } = CasePriority.Medium;

    [StringLength(100)]
    public string? Category { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public DateTime? ResolvedAt { get; set; }
    public DateTime? ClosedAt { get; set; }

    // Foreign Keys
    [Required]
    public string CreatedById { get; set; } = string.Empty;
    public string? AssignedToId { get; set; }

    // Navigation properties
    public virtual ApplicationUser CreatedBy { get; set; } = null!;
    public virtual ApplicationUser? AssignedTo { get; set; }
    public virtual ICollection<CaseNote> Notes { get; set; } = new List<CaseNote>();
    public virtual ICollection<CaseAttachment> Attachments { get; set; } = new List<CaseAttachment>();
    public virtual ICollection<CaseAudit> AuditHistory { get; set; } = new List<CaseAudit>();
}

public enum CaseStatus
{
    New = 0,
    Open = 1,
    InProgress = 2,
    PendingCustomer = 3,
    Resolved = 4,
    Closed = 5,
    Cancelled = 6
}

public enum CasePriority
{
    Low = 0,
    Medium = 1,
    High = 2,
    Critical = 3
}
