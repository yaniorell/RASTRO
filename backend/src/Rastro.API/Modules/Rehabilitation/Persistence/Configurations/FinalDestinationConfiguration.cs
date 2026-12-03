using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rastro.API.Infrastructure.Identity;
using Rastro.API.Modules.Rehabilitation.Entities;

namespace Rastro.API.Modules.Rehabilitation.Persistence.Configurations;

public sealed class FinalDestinationConfiguration : IEntityTypeConfiguration<FinalDestination>
{
    public void Configure(EntityTypeBuilder<FinalDestination> builder)
    {
        builder.ToTable("FinalDestinations");
        builder.HasKey(destination => destination.Id);

        builder.Property(destination => destination.AnimalName).IsRequired().HasMaxLength(150);
        builder.Property(destination => destination.Type).IsRequired().HasMaxLength(40);
        builder.Property(destination => destination.Date).HasColumnType("date");
        builder.Property(destination => destination.Destination).IsRequired().HasMaxLength(250);
        builder.Property(destination => destination.Responsible).IsRequired().HasMaxLength(150);
        builder.Property(destination => destination.Observation).IsRequired().HasMaxLength(2000);
        builder.Property(destination => destination.CreatedAtUtc)
            .HasColumnType("datetime2")
            .HasDefaultValueSql("SYSUTCDATETIME()");
        builder.Property(destination => destination.UpdatedAtUtc).HasColumnType("datetime2");

        builder.HasIndex(destination => new { destination.OrganizationId, destination.AnimalId });
        builder.HasOne<Organization>()
            .WithMany()
            .HasForeignKey(destination => destination.OrganizationId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
