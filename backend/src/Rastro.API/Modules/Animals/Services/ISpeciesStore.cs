using Rastro.API.Modules.Animals.Entities;

namespace Rastro.API.Modules.Animals.Services;

public interface ISpeciesStore
{
    Task<(IReadOnlyList<Species> Items, int Total)> ListAsync(
        string? search,
        bool? isActive,
        int skip,
        int take,
        CancellationToken cancellationToken = default);

    Task<Species?> FindByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<bool> ExistsCommonNameAsync(
        string commonName,
        int? excludeId = null,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsScientificNameAsync(
        string scientificName,
        int? excludeId = null,
        CancellationToken cancellationToken = default);

    Task AddAsync(Species species, CancellationToken cancellationToken = default);

    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
