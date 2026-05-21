using Microsoft.AspNetCore.Identity;

namespace VS2026EnterpriseCaseSystem.Models;

public class ApplicationUser : IdentityUser
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string FullName => $"{FirstName} {LastName}";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;

    // Navigation properties
    public virtual ICollection<Case> AssignedCases { get; set; } = new List<Case>();
    public virtual ICollection<Case> CreatedCases { get; set; } = new List<Case>();
    public virtual ICollection<CaseNote> CaseNotes { get; set; } = new List<CaseNote>();
}
