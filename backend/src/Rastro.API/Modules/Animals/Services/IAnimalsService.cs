using Rastro.API.Modules.Animals.DTOs;
using Rastro.API.Shared.Responses;

namespace Rastro.API.Modules.Animals.Services;

public interface IAnimalsService
{
    Task<PagedResult<AnimalDto>> ListAsync(
        int organizationId,
        AnimalListQuery query,
        PaginationQuery paging,
        CancellationToken cancellationToken = default);

    Task<AnimalDto> GetByIdAsync(
        int organizationId,
        int animalId,
        CancellationToken cancellationToken = default);

    Task<AnimalDto> CreateAsync(
        int organizationId,
        AnimalRequest request,
        CancellationToken cancellationToken = default);

    Task<AnimalDto> UpdateAsync(
        int organizationId,
        int animalId,
        AnimalRequest request,
        CancellationToken cancellationToken = default);

    Task<AnimalDto> VoidAsync(
        int organizationId,
        int animalId,
        AnularAnimalRequest request,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<HistorialAnimalDto>> ListHistoryAsync(
        int organizationId,
        int animalId,
        CancellationToken cancellationToken = default);

    Task<HistorialAnimalDto> AddGeneralEventAsync(
        int organizationId,
        int animalId,
        EventoGeneralRequest request,
        CancellationToken cancellationToken = default);

    Task<AnimalDto> ChangeStatusAsync(
        int organizationId,
        int animalId,
        CambiarEstadoAnimalRequest request,
        CancellationToken cancellationToken = default);
}
