using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using VS2026EnterpriseCaseSystem.Models;

namespace VS2026EnterpriseCaseSystem.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Case> Cases { get; set; } = null!;
    public DbSet<CaseNote> CaseNotes { get; set; } = null!;
    public DbSet<CaseAttachment> CaseAttachments { get; set; } = null!;
    public DbSet<CaseAudit> CaseAudits { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Case relationships
        builder.Entity<Case>()
            .HasOne(c => c.CreatedBy)
            .WithMany(u => u.CreatedCases)
            .HasForeignKey(c => c.CreatedById)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Case>()
            .HasOne(c => c.AssignedTo)
            .WithMany(u => u.AssignedCases)
            .HasForeignKey(c => c.AssignedToId)
            .OnDelete(DeleteBehavior.SetNull);

        // CaseNote relationships
        builder.Entity<CaseNote>()
            .HasOne(cn => cn.Case)
            .WithMany(c => c.Notes)
            .HasForeignKey(cn => cn.CaseId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<CaseNote>()
            .HasOne(cn => cn.CreatedBy)
            .WithMany(u => u.CaseNotes)
            .HasForeignKey(cn => cn.CreatedById)
            .OnDelete(DeleteBehavior.Restrict);

        // CaseAttachment relationships
        builder.Entity<CaseAttachment>()
            .HasOne(ca => ca.Case)
            .WithMany(c => c.Attachments)
            .HasForeignKey(ca => ca.CaseId)
            .OnDelete(DeleteBehavior.Cascade);

        // CaseAudit relationships
        builder.Entity<CaseAudit>()
            .HasOne(ca => ca.Case)
            .WithMany(c => c.AuditHistory)
            .HasForeignKey(ca => ca.CaseId)
            .OnDelete(DeleteBehavior.Cascade);

        // Indexes for performance
        builder.Entity<Case>()
            .HasIndex(c => c.Status);

        builder.Entity<Case>()
            .HasIndex(c => c.Priority);

        builder.Entity<Case>()
            .HasIndex(c => c.CreatedAt);

        builder.Entity<Case>()
            .HasIndex(c => c.AssignedToId);

        builder.Entity<CaseAudit>()
            .HasIndex(ca => ca.CreatedAt);
    }
}
