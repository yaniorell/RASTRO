using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rastro.API.Infrastructure.Identity;
using Rastro.API.Modules.Rehabilitation.Entities;

namespace Rastro.API.Modules.Rehabilitation.Persistence.Configurations;

public sealed class RehabilitationProcessConfiguration : IEntityTypeConfiguration<RehabilitationProcess>
{
    public void Configure(EntityTypeBuilder<RehabilitationProcess> builder)
    {
        builder.ToTable("RehabilitationProcesses");
        builder.HasKey(process => process.Id);

        builder.Property(process => process.AnimalName).IsRequired().HasMaxLength(150);
        builder.Property(process => process.Species).IsRequired().HasMaxLength(120);
        builder.Property(process => process.Stage).IsRequired().HasMaxLength(50);
        builder.Property(process => process.Status).IsRequired().HasMaxLength(30);
        builder.Property(process => process.Responsible).IsRequired().HasMaxLength(150);
        builder.Property(process => process.Observation).IsRequired().HasMaxLength(2000);
        builder.Property(process => process.EntryDate).HasColumnType("date");
        builder.Property(process => process.NextReviewDate).HasColumnType("date");
        builder.Property(process => process.CreatedAtUtc)
            .HasColumnType("datetime2")
            .HasDefaultValueSql("SYSUTCDATETIME()");
        builder.Property(process => process.UpdatedAtUtc).HasColumnType("datetime2");

        builder.HasIndex(process => new { process.OrganizationId, process.AnimalId });
        builder.HasOne<Organization>()
            .WithMany()
            .HasForeignKey(process => process.OrganizationId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
