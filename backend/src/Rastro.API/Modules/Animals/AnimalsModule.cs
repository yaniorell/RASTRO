using Rastro.API.Modules.Animals.Services;
using Rastro.API.Shared.Interfaces;

namespace Rastro.API.Modules.Animals;

/// <summary>
/// Extension point for the Animals module (species, animal records, intakes, rescue data).
/// Register module-specific services here without modifying Program.cs.
/// </summary>
public sealed class AnimalsModule : IModuleInstaller
{
    public void ConfigureServices(IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<ISpeciesStore, EfSpeciesStore>();
        services.AddScoped<ISpeciesService, SpeciesService>();
        services.AddScoped<IAnimalsStore, EfAnimalsStore>();
        services.AddScoped<IAnimalsService, AnimalsService>();
    }
}
