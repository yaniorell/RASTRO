using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rastro.API.Infrastructure.Identity;
using Rastro.API.Modules.Organizations.Entities;

namespace Rastro.API.Modules.Organizations.Persistence.Configurations;

public sealed class CampaignConfiguration : IEntityTypeConfiguration<Campaign>
{
    public void Configure(EntityTypeBuilder<Campaign> builder)
    {
        builder.ToTable("Campaigns", t =>
        {
            t.HasCheckConstraint("CK_Campaigns_Type", "[Type] IN ('awareness', 'fundraising')");
            t.HasCheckConstraint("CK_Campaigns_Status", "[Status] IN ('draft', 'active', 'finished')");
            t.HasCheckConstraint("CK_Campaigns_Dates", "[EndDate] IS NULL OR [EndDate] >= [StartDate]");
        });
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Title).IsRequired().HasMaxLength(200);
        builder.Property(c => c.Description).IsRequired().HasMaxLength(4000);
        builder.Property(c => c.Type).IsRequired().HasMaxLength(20);
        builder.Property(c => c.Status).IsRequired().HasMaxLength(20);
        builder.Property(c => c.StartDate).HasColumnType("date");
        builder.Property(c => c.EndDate).HasColumnType("date");
        builder.Property(c => c.CreatedAtUtc).HasColumnType("datetime2").HasDefaultValueSql("SYSUTCDATETIME()");
        builder.Property(c => c.UpdatedAtUtc).HasColumnType("datetime2");

        builder.HasIndex(c => new { c.OrganizationId, c.Status });

        builder.HasOne<Organization>()
            .WithMany()
            .HasForeignKey(c => c.OrganizationId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
