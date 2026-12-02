using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rastro.API.Infrastructure.Identity;
using Rastro.API.Modules.Organizations.Entities;

namespace Rastro.API.Modules.Organizations.Persistence.Configurations;

public sealed class PublicationConfiguration : IEntityTypeConfiguration<Publication>
{
    public void Configure(EntityTypeBuilder<Publication> builder)
    {
        builder.ToTable("Publications", t =>
            t.HasCheckConstraint("CK_Publications_Status", "[Status] IN ('draft', 'published')"));
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Title).IsRequired().HasMaxLength(200);
        builder.Property(p => p.Content).IsRequired().HasMaxLength(4000);
        builder.Property(p => p.Type).IsRequired().HasMaxLength(30);
        builder.Property(p => p.ImageUrl).HasMaxLength(300);
        builder.Property(p => p.Status).IsRequired().HasMaxLength(20);
        builder.Property(p => p.PublishedAtUtc).HasColumnType("datetime2");
        builder.Property(p => p.CreatedAtUtc).HasColumnType("datetime2").HasDefaultValueSql("SYSUTCDATETIME()");
        builder.Property(p => p.UpdatedAtUtc).HasColumnType("datetime2");

        builder.HasIndex(p => new { p.OrganizationId, p.Status });

        builder.HasOne<Organization>()
            .WithMany()
            .HasForeignKey(p => p.OrganizationId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(p => p.AuthorUserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
