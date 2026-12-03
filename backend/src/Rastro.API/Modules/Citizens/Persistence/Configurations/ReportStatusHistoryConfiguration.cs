using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rastro.API.Infrastructure.Identity;
using Rastro.API.Modules.Citizens.Entities;

namespace Rastro.API.Modules.Citizens.Persistence.Configurations;

public sealed class ReportStatusHistoryConfiguration : IEntityTypeConfiguration<ReportStatusHistory>
{
    public void Configure(EntityTypeBuilder<ReportStatusHistory> builder)
    {
        builder.ToTable("ReportStatusHistories", t =>
        {
            t.HasCheckConstraint(
                "CK_ReportStatusHistories_NewStatus",
                "[NewStatus] IN ('received', 'in_review', 'needs_info', 'derived', 'accepted', 'linked', 'resolved', 'rejected', 'cancelled')");
        });

        builder.HasKey(h => h.Id);

        builder.Property(h => h.PreviousStatus).HasMaxLength(30);
        builder.Property(h => h.NewStatus).IsRequired().HasMaxLength(30);
        builder.Property(h => h.PublicComment).HasMaxLength(1000);
        builder.Property(h => h.InternalComment).HasMaxLength(1000);
        builder.Property(h => h.ChangedAtUtc).HasColumnType("datetime2").HasDefaultValueSql("SYSUTCDATETIME()");

        builder.HasIndex(h => new { h.ReportId, h.ChangedAtUtc });

        builder.HasOne(h => h.Report)
            .WithMany(r => r.StatusHistory)
            .HasForeignKey(h => h.ReportId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(h => h.ChangedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Organization>()
            .WithMany()
            .HasForeignKey(h => h.TargetOrganizationId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
