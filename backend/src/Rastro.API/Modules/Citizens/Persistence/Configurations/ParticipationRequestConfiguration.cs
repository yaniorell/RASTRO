using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rastro.API.Infrastructure.Identity;
using Rastro.API.Modules.Citizens.Entities;

namespace Rastro.API.Modules.Citizens.Persistence.Configurations;

public sealed class ParticipationRequestConfiguration : IEntityTypeConfiguration<ParticipationRequest>
{
    public void Configure(EntityTypeBuilder<ParticipationRequest> builder)
    {
        builder.ToTable("ParticipationRequests", t =>
        {
            t.HasCheckConstraint(
                "CK_ParticipationRequests_ReferenceType",
                "[ReferenceType] IN ('general', 'campaign', 'need')");
            t.HasCheckConstraint(
                "CK_ParticipationRequests_Status",
                "[Status] IN ('pending', 'in_review', 'approved', 'rejected', 'cancelled')");
        });

        builder.HasKey(r => r.Id);

        builder.Property(r => r.ReferenceType).IsRequired().HasMaxLength(20).HasDefaultValue("general");
        builder.Property(r => r.ReferenceKey).IsRequired().HasMaxLength(50).HasDefaultValue("general");
        builder.Property(r => r.ReferenceTitleSnapshot).HasMaxLength(200);
        builder.Property(r => r.InterestArea).IsRequired().HasMaxLength(100);
        builder.Property(r => r.Message).IsRequired().HasMaxLength(1500);
        builder.Property(r => r.Availability).HasMaxLength(200);
        builder.Property(r => r.Status).IsRequired().HasMaxLength(20).HasDefaultValue("pending");
        builder.Property(r => r.OrganizationResponse).HasMaxLength(1000);
        builder.Property(r => r.ReviewedAtUtc).HasColumnType("datetime2");
        builder.Property(r => r.RowVersion).IsRowVersion();
        builder.Property(r => r.CreatedAtUtc).HasColumnType("datetime2").HasDefaultValueSql("SYSUTCDATETIME()");
        builder.Property(r => r.UpdatedAtUtc).HasColumnType("datetime2");

        builder.HasIndex(r => new { r.CitizenUserId, r.CreatedAtUtc });
        builder.HasIndex(r => new { r.OrganizationId, r.Status });
        builder.HasIndex(r => new { r.CitizenUserId, r.OrganizationId, r.ReferenceKey })
            .IsUnique()
            .HasFilter("[Status] IN ('pending', 'in_review')");

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(r => r.CitizenUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Organization>()
            .WithMany()
            .HasForeignKey(r => r.OrganizationId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(r => r.ReviewedByUserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
