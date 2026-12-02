using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rastro.API.Infrastructure.Identity;
using Rastro.API.Modules.Organizations.Entities;

namespace Rastro.API.Modules.Organizations.Persistence.Configurations;

public sealed class DonationChannelConfiguration : IEntityTypeConfiguration<DonationChannel>
{
    public void Configure(EntityTypeBuilder<DonationChannel> builder)
    {
        builder.ToTable("DonationChannels", t =>
            t.HasCheckConstraint("CK_DonationChannels_Type", "[Type] IN ('account', 'link', 'qr')"));
        builder.HasKey(d => d.Id);

        builder.Property(d => d.Type).IsRequired().HasMaxLength(20);
        builder.Property(d => d.Detail).IsRequired().HasMaxLength(500);
        builder.Property(d => d.IsActive).HasDefaultValue(true);
        builder.Property(d => d.CreatedAtUtc).HasColumnType("datetime2").HasDefaultValueSql("SYSUTCDATETIME()");
        builder.Property(d => d.UpdatedAtUtc).HasColumnType("datetime2");

        builder.HasIndex(d => d.OrganizationId);

        builder.HasOne<Organization>()
            .WithMany()
            .HasForeignKey(d => d.OrganizationId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
