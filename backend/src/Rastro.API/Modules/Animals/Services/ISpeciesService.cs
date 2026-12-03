using Rastro.API.Modules.Animals.DTOs;
using Rastro.API.Shared.Responses;

namespace Rastro.API.Modules.Animals.Services;

public interface ISpeciesService
{
    Task<PagedResult<EspecieDto>> ListAsync(
        string? search,
        bool? activo,
        PaginationQuery paging,
        CancellationToken cancellationToken = default);

    Task<EspecieDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<EspecieDto> CreateAsync(EspecieRequest request, CancellationToken cancellationToken = default);

    Task<EspecieDto> UpdateAsync(int id, EspecieRequest request, CancellationToken cancellationToken = default);

    Task<EspecieDto> SetActiveAsync(int id, EspecieActivaRequest request, CancellationToken cancellationToken = default);
}
