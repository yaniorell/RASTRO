using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rastro.API.Infrastructure.Identity;
using Rastro.API.Modules.Organizations.Entities;

namespace Rastro.API.Modules.Organizations.Persistence.Configurations;

public sealed class NeedConfiguration : IEntityTypeConfiguration<Need>
{
    public void Configure(EntityTypeBuilder<Need> builder)
    {
        builder.ToTable("Needs", t =>
        {
            t.HasCheckConstraint("CK_Needs_Priority", "[Priority] IN ('low', 'medium', 'high')");
            t.HasCheckConstraint("CK_Needs_Status", "[Status] IN ('open', 'covered')");
        });
        builder.HasKey(n => n.Id);

        builder.Property(n => n.Description).IsRequired().HasMaxLength(500);
        builder.Property(n => n.Priority).IsRequired().HasMaxLength(20);
        builder.Property(n => n.Status).IsRequired().HasMaxLength(20);
        builder.Property(n => n.CreatedAtUtc).HasColumnType("datetime2").HasDefaultValueSql("SYSUTCDATETIME()");
        builder.Property(n => n.UpdatedAtUtc).HasColumnType("datetime2");

        builder.HasIndex(n => new { n.OrganizationId, n.Status });

        builder.HasOne<Organization>()
            .WithMany()
            .HasForeignKey(n => n.OrganizationId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
