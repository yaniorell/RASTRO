using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rastro.API.Infrastructure.Identity;
using Rastro.API.Modules.Citizens.Entities;

namespace Rastro.API.Modules.Citizens.Persistence.Configurations;

public sealed class ReportEvidenceConfiguration : IEntityTypeConfiguration<ReportEvidence>
{
    public void Configure(EntityTypeBuilder<ReportEvidence> builder)
    {
        builder.ToTable("ReportEvidences", t =>
        {
            t.HasCheckConstraint(
                "CK_ReportEvidences_ContentType",
                "[ContentType] IN ('image/jpeg', 'image/png', 'image/webp')");
            t.HasCheckConstraint(
                "CK_ReportEvidences_SizeBytes",
                "[SizeBytes] > 0 AND [SizeBytes] <= 5242880");
        });

        builder.HasKey(e => e.Id);

        builder.Property(e => e.StoredFileName).IsRequired().HasMaxLength(100);
        builder.Property(e => e.OriginalFileName).IsRequired().HasMaxLength(255);
        builder.Property(e => e.ContentType).IsRequired().HasMaxLength(50);
        builder.Property(e => e.SizeBytes).IsRequired();
        builder.Property(e => e.StorageKey).IsRequired().HasMaxLength(300);
        builder.Property(e => e.Caption).HasMaxLength(250);
        builder.Property(e => e.CreatedAtUtc).HasColumnType("datetime2").HasDefaultValueSql("SYSUTCDATETIME()");

        builder.HasIndex(e => e.ReportId);

        builder.HasOne(e => e.Report)
            .WithMany(r => r.Evidences)
            .HasForeignKey(e => e.ReportId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(e => e.UploadedByUserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
