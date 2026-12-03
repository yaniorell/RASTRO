using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rastro.API.Infrastructure.Identity;
using Rastro.API.Modules.Citizens.Entities;

namespace Rastro.API.Modules.Citizens.Persistence.Configurations;

public sealed class CitizenReportConfiguration : IEntityTypeConfiguration<CitizenReport>
{
    public void Configure(EntityTypeBuilder<CitizenReport> builder)
    {
        builder.ToTable("CitizenReports", t =>
        {
            t.HasCheckConstraint(
                "CK_CitizenReports_IncidentType",
                "[IncidentType] IN ('injured', 'trapped', 'abandoned', 'at_risk', 'urban_sighting', 'trafficking', 'other')");
            t.HasCheckConstraint(
                "CK_CitizenReports_Status",
                "[Status] IN ('received', 'in_review', 'needs_info', 'derived', 'accepted', 'linked', 'resolved', 'rejected', 'cancelled')");
            t.HasCheckConstraint("CK_CitizenReports_EstimatedCount", "[EstimatedCount] >= 1");
            t.HasCheckConstraint("CK_CitizenReports_Latitude", "[Latitude] IS NULL OR ([Latitude] >= -90 AND [Latitude] <= 90)");
            t.HasCheckConstraint("CK_CitizenReports_Longitude", "[Longitude] IS NULL OR ([Longitude] >= -180 AND [Longitude] <= 180)");
            t.HasCheckConstraint(
                "CK_CitizenReports_CoordinatesPair",
                "([Latitude] IS NULL AND [Longitude] IS NULL) OR ([Latitude] IS NOT NULL AND [Longitude] IS NOT NULL)");
        });

        builder.HasKey(r => r.Id);

        builder.Property(r => r.TrackingCode).IsRequired();
        builder.Property(r => r.IncidentType).IsRequired().HasMaxLength(30);
        builder.Property(r => r.Description).IsRequired().HasMaxLength(4000);
        builder.Property(r => r.ObservedSpeciesText).HasMaxLength(150);
        builder.Property(r => r.EstimatedCount).HasDefaultValue(1);
        builder.Property(r => r.ObservedAtUtc).HasColumnType("datetime2");

        builder.Property(r => r.Department).IsRequired().HasMaxLength(100);
        builder.Property(r => r.Municipality).IsRequired().HasMaxLength(100);
        builder.Property(r => r.GeneralZone).IsRequired().HasMaxLength(200);
        builder.Property(r => r.ExactAddressReference).HasMaxLength(300);
        builder.Property(r => r.Latitude).HasPrecision(9, 6);
        builder.Property(r => r.Longitude).HasPrecision(9, 6);
        builder.Property(r => r.ContactPhone).HasMaxLength(30);

        builder.Property(r => r.Status).IsRequired().HasMaxLength(30).HasDefaultValue("received");
        builder.Property(r => r.PublicResolutionSummary).HasMaxLength(1000);
        builder.Property(r => r.ReviewedAtUtc).HasColumnType("datetime2");
        builder.Property(r => r.ClosedAtUtc).HasColumnType("datetime2");
        builder.Property(r => r.RowVersion).IsRowVersion();
        builder.Property(r => r.CreatedAtUtc).HasColumnType("datetime2").HasDefaultValueSql("SYSUTCDATETIME()");
        builder.Property(r => r.UpdatedAtUtc).HasColumnType("datetime2");

        builder.HasIndex(r => r.TrackingCode).IsUnique();
        builder.HasIndex(r => new { r.ReporterUserId, r.CreatedAtUtc });
        builder.HasIndex(r => new { r.AssignedOrganizationId, r.Status });
        builder.HasIndex(r => new { r.Status, r.CreatedAtUtc });

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(r => r.ReporterUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Organization>()
            .WithMany()
            .HasForeignKey(r => r.AssignedOrganizationId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(r => r.ReviewerUserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
