using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rastro.API.Modules.Animals.Entities;

namespace Rastro.API.Modules.Animals.Persistence.Configurations;

public sealed class SpeciesConfiguration : IEntityTypeConfiguration<Species>
{
    public void Configure(EntityTypeBuilder<Species> builder)
    {
        builder.ToTable("Species");
        builder.HasKey(s => s.Id);

        builder.Property(s => s.CommonName).IsRequired().HasMaxLength(150);
        builder.Property(s => s.ScientificName).HasMaxLength(200);
        builder.Property(s => s.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(s => s.CreatedAtUtc).HasColumnType("datetime2").HasDefaultValueSql("SYSUTCDATETIME()");
        builder.Property(s => s.UpdatedAtUtc).HasColumnType("datetime2");

        builder.HasIndex(s => s.CommonName).IsUnique();
        builder.HasIndex(s => s.ScientificName)
            .IsUnique()
            .HasFilter("[ScientificName] IS NOT NULL");
        builder.HasIndex(s => s.IsActive);
    }
}
