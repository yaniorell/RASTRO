using Rastro.API.Modules.Organizations.DTOs;

namespace Rastro.API.Modules.Organizations.Services;

public interface ICampaignsService
{
    Task<IReadOnlyList<CampanaDto>> ListAsync(int organizationId, CancellationToken ct);
    Task<CampanaDto> CreateAsync(int organizationId, CampanaRequest request, CancellationToken ct);
    Task<CampanaDto> UpdateAsync(int organizationId, int campaignId, CampanaRequest request, CancellationToken ct);
    Task DeleteAsync(int organizationId, int campaignId, CancellationToken ct);
}
