using Rastro.API.Modules.Animals.Entities;

namespace Rastro.API.Modules.Animals.Services;

public sealed record AnimalRecord(
    Animal Animal,
    string? VoidedByUserName,
    string? SpeciesCommonName = null,
    string? SpeciesScientificName = null);

public sealed record AnimalHistoryRecord(AnimalHistory History, string? ChangedByUserName);

public interface IAnimalsStore
{
    Task<bool> OrganizationExistsAsync(int organizationId, CancellationToken cancellationToken = default);

    Task<Species?> FindSpeciesByIdAsync(int speciesId, CancellationToken cancellationToken = default);

    Task<string?> FindUserFullNameAsync(int userId, CancellationToken cancellationToken = default);

    Task<(IReadOnlyList<AnimalRecord> Items, int Total)> ListAsync(
        int organizationId,
        string? search,
        int? speciesId,
        string? generalStatus,
        bool includeVoided,
        int skip,
        int take,
        CancellationToken cancellationToken = default);

    Task<AnimalRecord?> FindByIdAsync(
        int organizationId,
        int animalId,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsInternalCodeAsync(
        int organizationId,
        string internalCode,
        int? excludeAnimalId = null,
        CancellationToken cancellationToken = default);

    Task CreateWithInitialHistoryAsync(
        Animal animal,
        AnimalHistory initialHistory,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<AnimalHistoryRecord>> ListHistoryAsync(
        int organizationId,
        int animalId,
        CancellationToken cancellationToken = default);

    Task AddHistoryEventAsync(
        AnimalHistory history,
        CancellationToken cancellationToken = default);

    Task ChangeStatusWithHistoryAsync(
        Animal animal,
        AnimalHistory statusHistory,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
