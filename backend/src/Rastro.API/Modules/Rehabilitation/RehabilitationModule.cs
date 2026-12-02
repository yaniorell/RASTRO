using Rastro.API.Shared.Interfaces;

namespace Rastro.API.Modules.Rehabilitation;

/// <summary>
/// Extension point for the Rehabilitation module (rehabilitation tracking, releases, transfers, final destinations).
/// Register module-specific services here without modifying Program.cs.
/// </summary>
public sealed class RehabilitationModule : IModuleInstaller
{
    public void ConfigureServices(IServiceCollection services, IConfiguration configuration)
    {
        // Module services will be registered here by the Rehabilitation owner.
    }
}
