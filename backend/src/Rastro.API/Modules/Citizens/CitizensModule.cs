using Rastro.API.Modules.Citizens.Services;
using Rastro.API.Shared.Interfaces;

namespace Rastro.API.Modules.Citizens;

/// <summary>
/// Registro de servicios exclusivos del módulo Ciudadanos y participación.
/// </summary>
public sealed class CitizensModule : IModuleInstaller
{
    public void ConfigureServices(IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<ICitizenProfileService, CitizenProfileService>();
        services.AddScoped<ICitizenReportsService, CitizenReportsService>();
        services.AddScoped<ICitizenReportIntegrationService, CitizenReportsService>();
        services.AddScoped<IParticipationService, ParticipationService>();
        services.AddScoped<IReportEvidenceStorage, LocalReportEvidenceStorage>();
    }
}
