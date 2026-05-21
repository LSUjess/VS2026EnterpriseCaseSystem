using System.ComponentModel.DataAnnotations;

namespace VS2026EnterpriseCaseSystem.Models;

public class CaseAttachment
{
    public int Id { get; set; }

    public int CaseId { get; set; }

    [Required]
    [StringLength(255)]
    public string FileName { get; set; } = string.Empty;

    [Required]
    [StringLength(500)]
    public string FilePath { get; set; } = string.Empty;

    [StringLength(100)]
    public string? ContentType { get; set; }

    public long FileSize { get; set; }

    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

    [Required]
    public string UploadedById { get; set; } = string.Empty;

    // Navigation properties
    public virtual Case Case { get; set; } = null!;
    public virtual ApplicationUser UploadedBy { get; set; } = null!;
}
