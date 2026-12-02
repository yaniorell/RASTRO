using Rastro.API.Modules.Organizations.DTOs;

namespace Rastro.API.Modules.Organizations.Services;

public interface INeedsService
{
    Task<IReadOnlyList<NecesidadDto>> ListAsync(int organizationId, CancellationToken ct);
    Task<NecesidadDto> CreateAsync(int organizationId, NecesidadRequest request, CancellationToken ct);
    Task<NecesidadDto> UpdateAsync(int organizationId, int needId, NecesidadRequest request, CancellationToken ct);
    Task DeleteAsync(int organizationId, int needId, CancellationToken ct);
}
