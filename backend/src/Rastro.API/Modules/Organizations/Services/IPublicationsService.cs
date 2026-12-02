using Rastro.API.Modules.Organizations.DTOs;

namespace Rastro.API.Modules.Organizations.Services;

public interface IPublicationsService
{
    Task<IReadOnlyList<PublicacionDto>> ListAsync(int organizationId, CancellationToken ct);
    Task<PublicacionDto> CreateAsync(int organizationId, PublicacionRequest request, CancellationToken ct);
    Task<PublicacionDto> UpdateAsync(int organizationId, int publicationId, PublicacionRequest request, CancellationToken ct);
    Task DeleteAsync(int organizationId, int publicationId, CancellationToken ct);
}
