using Rastro.API.Shared.Interfaces;

namespace Rastro.API.Modules.Citizens;

/// <summary>
/// Extension point for the Citizens module (citizen profiles, wildlife reports, follow-up, volunteering).
/// Register module-specific services here without modifying Program.cs.
/// </summary>
public sealed class CitizensModule : IModuleInstaller
{
    public void ConfigureServices(IServiceCollection services, IConfiguration configuration)
    {
        // Module services will be registered here by the Citizens owner.
    }
}
