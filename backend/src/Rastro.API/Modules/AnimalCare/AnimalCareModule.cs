using Rastro.API.Shared.Interfaces;

namespace Rastro.API.Modules.AnimalCare;

/// <summary>
/// Extension point for the AnimalCare module (veterinary records, diagnoses, treatments, feeding, enclosures).
/// Register module-specific services here without modifying Program.cs.
/// </summary>
public sealed class AnimalCareModule : IModuleInstaller
{
    public void ConfigureServices(IServiceCollection services, IConfiguration configuration)
    {
        // Module services will be registered here by the AnimalCare owner.
    }
}
