using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Rastro.API.Infrastructure.Identity;
using Rastro.API.Shared.Constants;

namespace Rastro.API.Infrastructure.Persistence.Seeders;

/// <summary>
/// Seeds the global Identity roles deterministically.
/// Organizational roles (administradorOrganizacion, veterinario, cuidador) are NOT seeded here
/// because they exist exclusively in OrganizationMembers.
/// </summary>
public static class IdentitySeeder
{
    private static readonly (string Name, string Description)[] GlobalRoleDefinitions =
    [
        (Roles.PlatformAdmin, "Administrador global de la plataforma RASTRO"),
        (Roles.Citizen, "Ciudadano registrado en la plataforma pública")
    ];

    public static async Task SeedGlobalRolesAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        if (!await dbContext.Database.CanConnectAsync())
        {
            return;
        }

        var appliedMigrations = await dbContext.Database.GetAppliedMigrationsAsync();
        if (!appliedMigrations.Any())
        {
            return;
        }

        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<ApplicationRole>>();

        foreach (var (name, description) in GlobalRoleDefinitions)
        {
            if (await roleManager.RoleExistsAsync(name))
            {
                continue;
            }

            var result = await roleManager.CreateAsync(new ApplicationRole
            {
                Name = name,
                Description = description
            });

            if (!result.Succeeded)
            {
                var errors = string.Join("; ", result.Errors.Select(e => e.Description));
                throw new InvalidOperationException($"No se pudo crear el rol global '{name}': {errors}");
            }
        }
    }
}
