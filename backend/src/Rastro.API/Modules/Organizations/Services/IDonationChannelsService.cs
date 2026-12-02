using Rastro.API.Modules.Organizations.DTOs;

namespace Rastro.API.Modules.Organizations.Services;

public interface IDonationChannelsService
{
    Task<IReadOnlyList<CanalDonacionDto>> ListAsync(int organizationId, CancellationToken ct);
    Task<CanalDonacionDto> CreateAsync(int organizationId, CanalDonacionRequest request, CancellationToken ct);
    Task<CanalDonacionDto> UpdateAsync(int organizationId, int channelId, CanalDonacionRequest request, CancellationToken ct);
    Task DeleteAsync(int organizationId, int channelId, CancellationToken ct);
}
