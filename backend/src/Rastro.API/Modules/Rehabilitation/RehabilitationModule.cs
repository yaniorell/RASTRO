using Rastro.API.Shared.Interfaces;
using Rastro.API.Modules.Rehabilitation.Services;

namespace Rastro.API.Modules.Rehabilitation;

/// <summary>
/// Extension point for the Rehabilitation module (rehabilitation tracking, releases, transfers, final destinations).
/// Register module-specific services here without modifying Program.cs.
/// </summary>
public sealed class RehabilitationModule : IModuleInstaller
{
    public void ConfigureServices(IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IRehabilitationService, RehabilitationService>();
    }
}
