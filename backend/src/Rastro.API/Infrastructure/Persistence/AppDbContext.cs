using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Rastro.API.Infrastructure.Identity;

namespace Rastro.API.Infrastructure.Persistence;

/// <summary>
/// Central Entity Framework Core DbContext shared across all backend modules.
/// Modules must use DbContext.Set&lt;TEntity&gt;() and IEntityTypeConfiguration&lt;TEntity&gt;
/// instead of adding module DbSets here, preventing merge conflicts.
/// </summary>
public sealed class AppDbContext(DbContextOptions<AppDbContext> options)
    : IdentityDbContext<ApplicationUser, ApplicationRole, int>(options)
{
    public DbSet<Organization> Organizations => Set<Organization>();
    public DbSet<OrganizationMember> OrganizationMembers => Set<OrganizationMember>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Auto-discovers Fluent API configurations in Infrastructure and all Modules.
        builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
