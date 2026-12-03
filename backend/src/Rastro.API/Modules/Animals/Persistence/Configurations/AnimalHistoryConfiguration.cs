using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rastro.API.Infrastructure.Identity;
using Rastro.API.Modules.Animals.Entities;

namespace Rastro.API.Modules.Animals.Persistence.Configurations;

public sealed class AnimalHistoryConfiguration : IEntityTypeConfiguration<AnimalHistory>
{
    public void Configure(EntityTypeBuilder<AnimalHistory> builder)
    {
        var previousStatuses = AnimalCatalog.InList("PreviousStatus", AnimalCatalog.Statuses);
        var newStatuses = AnimalCatalog.InList("NewStatus", AnimalCatalog.Statuses);

        builder.ToTable("AnimalHistories", table =>
        {
            table.HasCheckConstraint("CK_AnimalHistories_EventType", AnimalCatalog.InList("EventType", AnimalCatalog.EventTypes));
            table.HasCheckConstraint(
                "CK_AnimalHistories_StatusChange",
                $"([EventType] = '{AnimalCatalog.GeneralEvent}' AND [PreviousStatus] IS NULL AND [NewStatus] IS NULL) " +
                $"OR ([EventType] = '{AnimalCatalog.StatusChange}' AND ([PreviousStatus] IS NULL OR ({previousStatuses} AND [PreviousStatus] <> [NewStatus])) AND {newStatuses})");
        });
        builder.HasKey(h => h.Id);

        builder.Property(h => h.EventType).IsRequired().HasMaxLength(30);
        builder.Property(h => h.PreviousStatus).HasMaxLength(30);
        builder.Property(h => h.NewStatus).HasMaxLength(30);
        builder.Property(h => h.Description).IsRequired().HasMaxLength(1000);
        builder.Property(h => h.EventDateUtc).HasColumnType("datetime2");
        builder.Property(h => h.CreatedAtUtc).HasColumnType("datetime2").HasDefaultValueSql("SYSUTCDATETIME()");

        builder.HasIndex(h => new { h.AnimalId, h.EventDateUtc });

        builder.HasOne(h => h.Animal)
            .WithMany()
            .HasForeignKey(h => h.AnimalId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(h => h.ChangedByUserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
