using Rastro.API.Modules.Organizations.DTOs;
using Rastro.API.Shared.Responses;

namespace Rastro.API.Modules.Organizations.Services;

public interface IOrganizationsService
{
    Task<PagedResult<OrganizacionDto>> ListPublicAsync(string? search, PaginationQuery paging, CancellationToken ct);
    Task<OrganizacionDto?> GetPublicAsync(int organizationId, CancellationToken ct);
    Task<IReadOnlyList<PublicacionDto>> ListPublishedPublicationsAsync(int organizationId, CancellationToken ct);
    Task<IReadOnlyList<CampanaDto>> ListActiveCampaignsAsync(int organizationId, CancellationToken ct);
    Task<IReadOnlyList<CanalDonacionDto>> ListActiveDonationChannelsAsync(int organizationId, CancellationToken ct);
    Task<IReadOnlyList<NecesidadDto>> ListOpenNeedsAsync(int organizationId, CancellationToken ct);
}
