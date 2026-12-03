using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rastro.API.Infrastructure.Identity;
using Rastro.API.Modules.Animals.Entities;

namespace Rastro.API.Modules.Animals.Persistence.Configurations;

public sealed class AnimalConfiguration : IEntityTypeConfiguration<Animal>
{
    public void Configure(EntityTypeBuilder<Animal> builder)
    {
        builder.ToTable("Animals", table =>
        {
            table.HasCheckConstraint("CK_Animals_Sex", AnimalCatalog.InList("Sex", AnimalCatalog.Sexes));
            table.HasCheckConstraint("CK_Animals_GeneralStatus", AnimalCatalog.InList("GeneralStatus", AnimalCatalog.Statuses));
            table.HasCheckConstraint(
                "CK_Animals_Void",
                "([IsVoided] = 0 AND [VoidReason] IS NULL AND [VoidedAtUtc] IS NULL AND [VoidedByUserId] IS NULL) " +
                "OR ([IsVoided] = 1 AND [VoidReason] IS NOT NULL AND [VoidedAtUtc] IS NOT NULL AND [VoidedByUserId] IS NOT NULL)");
        });
        builder.HasKey(a => a.Id);

        builder.Property(a => a.InternalCode).HasMaxLength(50);
        builder.Property(a => a.Name).HasMaxLength(100);
        builder.Property(a => a.Sex).IsRequired().HasMaxLength(20);
        builder.Property(a => a.ApproximateAge).HasMaxLength(50);
        builder.Property(a => a.AdmissionDate).HasColumnType("date");
        builder.Property(a => a.AdmissionOrigin).HasMaxLength(200);
        builder.Property(a => a.RescueDescription).HasMaxLength(4000);
        builder.Property(a => a.GeneralStatus).IsRequired().HasMaxLength(30);
        builder.Property(a => a.IsVoided).IsRequired().HasDefaultValue(false);
        builder.Property(a => a.VoidReason).HasMaxLength(500);
        builder.Property(a => a.VoidedAtUtc).HasColumnType("datetime2");
        builder.Property(a => a.CreatedAtUtc).HasColumnType("datetime2").HasDefaultValueSql("SYSUTCDATETIME()");
        builder.Property(a => a.UpdatedAtUtc).HasColumnType("datetime2");

        builder.HasIndex(a => new { a.OrganizationId, a.GeneralStatus });
        builder.HasIndex(a => new { a.OrganizationId, a.SpeciesId });
        builder.HasIndex(a => new { a.OrganizationId, a.InternalCode })
            .IsUnique()
            .HasFilter("[InternalCode] IS NOT NULL");

        builder.HasOne<Organization>()
            .WithMany()
            .HasForeignKey(a => a.OrganizationId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(a => a.Species)
            .WithMany()
            .HasForeignKey(a => a.SpeciesId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(a => a.VoidedByUserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
