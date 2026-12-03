using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rastro.API.Infrastructure.Identity;
using Rastro.API.Modules.Citizens.Entities;

namespace Rastro.API.Modules.Citizens.Persistence.Configurations;

public sealed class CitizenProfileConfiguration : IEntityTypeConfiguration<CitizenProfile>
{
    public void Configure(EntityTypeBuilder<CitizenProfile> builder)
    {
        builder.ToTable("CitizenProfiles");
        builder.HasKey(p => p.Id);

        builder.Property(p => p.ContactPhone).HasMaxLength(30);
        builder.Property(p => p.Department).HasMaxLength(100);
        builder.Property(p => p.Municipality).HasMaxLength(100);
        builder.Property(p => p.ReferenceZone).HasMaxLength(200);
        builder.Property(p => p.SkillsSummary).HasMaxLength(500);
        builder.Property(p => p.Availability).HasMaxLength(200);
        builder.Property(p => p.AcceptsPrivacyPolicy).HasDefaultValue(false);
        builder.Property(p => p.PolicyAcceptedAtUtc).HasColumnType("datetime2");
        builder.Property(p => p.CreatedAtUtc).HasColumnType("datetime2").HasDefaultValueSql("SYSUTCDATETIME()");
        builder.Property(p => p.UpdatedAtUtc).HasColumnType("datetime2");

        builder.HasIndex(p => p.UserId).IsUnique();

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(p => p.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
