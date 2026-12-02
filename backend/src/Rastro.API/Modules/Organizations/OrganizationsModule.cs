using Rastro.API.Modules.Organizations.Services;
using Rastro.API.Shared.Interfaces;

namespace Rastro.API.Modules.Organizations;

/// <summary>
/// Extension point for the Organizations module (organizations, publications, campaigns, donation channels, needs).
/// Register module-specific services here without modifying Program.cs.
/// </summary>
public sealed class OrganizationsModule : IModuleInstaller
{
    public void ConfigureServices(IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IOrganizationsService, OrganizationsService>();
        services.AddScoped<INeedsService, NeedsService>();
        services.AddScoped<IPublicationsService, PublicationsService>();
        services.AddScoped<ICampaignsService, CampaignsService>();
        services.AddScoped<IDonationChannelsService, DonationChannelsService>();
    }
}

