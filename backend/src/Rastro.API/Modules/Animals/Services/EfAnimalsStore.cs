using Microsoft.EntityFrameworkCore;
using Rastro.API.Infrastructure.Identity;
using Rastro.API.Infrastructure.Persistence;
using Rastro.API.Modules.Animals.Entities;

namespace Rastro.API.Modules.Animals.Services;

public sealed class EfAnimalsStore(AppDbContext db) : IAnimalsStore
{
    public Task<bool> OrganizationExistsAsync(int organizationId, CancellationToken cancellationToken = default) =>
        db.Set<Organization>()
            .AsNoTracking()
            .AnyAsync(o => o.Id == organizationId && o.IsActive, cancellationToken);

    public Task<Species?> FindSpeciesByIdAsync(int speciesId, CancellationToken cancellationToken = default) =>
        db.Set<Species>()
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == speciesId, cancellationToken);

    public Task<string?> FindUserFullNameAsync(int userId, CancellationToken cancellationToken = default) =>
        db.Set<ApplicationUser>()
            .AsNoTracking()
            .Where(u => u.Id == userId)
            .Select(u => u.FullName)
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<(IReadOnlyList<AnimalRecord> Items, int Total)> ListAsync(
        int organizationId,
        string? search,
        int? speciesId,
        string? generalStatus,
        bool includeVoided,
        int skip,
        int take,
        CancellationToken cancellationToken = default)
    {
        var query = db.Set<Animal>()
            .AsNoTracking()
            .Where(a => a.OrganizationId == organizationId);

        if (!includeVoided)
        {
            query = query.Where(a => !a.IsVoided);
        }

        if (speciesId.HasValue)
        {
            query = query.Where(a => a.SpeciesId == speciesId.Value);
        }

        if (!string.IsNullOrWhiteSpace(generalStatus))
        {
            query = query.Where(a => a.GeneralStatus == generalStatus);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(a =>
                (a.InternalCode != null && a.InternalCode.Contains(term)) ||
                (a.Name != null && a.Name.Contains(term)));
        }

        var total = await query.CountAsync(cancellationToken);

        var rows = await query
            .OrderByDescending(a => a.AdmissionDate)
            .ThenByDescending(a => a.Id)
            .Skip(skip)
            .Take(take)
            .Select(a => new
            {
                Animal = a,
                SpeciesCommonName = a.Species != null ? a.Species.CommonName : null,
                SpeciesScientificName = a.Species != null ? a.Species.ScientificName : null,
                VoidedByUserName = a.VoidedByUserId.HasValue
                    ? db.Set<ApplicationUser>()
                        .Where(u => u.Id == a.VoidedByUserId.Value)
                        .Select(u => u.FullName)
                        .FirstOrDefault()
                    : null
            })
            .ToListAsync(cancellationToken);

        var items = rows
            .Select(r => new AnimalRecord(
                r.Animal,
                r.VoidedByUserName,
                r.SpeciesCommonName,
                r.SpeciesScientificName))
            .ToList();
        return (items, total);
    }

    public async Task<AnimalRecord?> FindByIdAsync(
        int organizationId,
        int animalId,
        CancellationToken cancellationToken = default)
    {
        var row = await db.Set<Animal>()
            .Where(a => a.Id == animalId && a.OrganizationId == organizationId)
            .Select(a => new
            {
                Animal = a,
                SpeciesCommonName = a.Species != null ? a.Species.CommonName : null,
                SpeciesScientificName = a.Species != null ? a.Species.ScientificName : null,
                VoidedByUserName = a.VoidedByUserId.HasValue
                    ? db.Set<ApplicationUser>()
                        .Where(u => u.Id == a.VoidedByUserId.Value)
                        .Select(u => u.FullName)
                        .FirstOrDefault()
                    : null
            })
            .FirstOrDefaultAsync(cancellationToken);

        return row is null
            ? null
            : new AnimalRecord(
                row.Animal,
                row.VoidedByUserName,
                row.SpeciesCommonName,
                row.SpeciesScientificName);
    }

    public Task<bool> ExistsInternalCodeAsync(
        int organizationId,
        string internalCode,
        int? excludeAnimalId = null,
        CancellationToken cancellationToken = default)
    {
        var normalized = internalCode.ToLower();
        return db.Set<Animal>()
            .AsNoTracking()
            .AnyAsync(
                a => a.OrganizationId == organizationId
                     && a.InternalCode != null
                     && a.InternalCode.ToLower() == normalized
                     && (!excludeAnimalId.HasValue || a.Id != excludeAnimalId.Value),
                cancellationToken);
    }

    public async Task CreateWithInitialHistoryAsync(
        Animal animal,
        AnimalHistory initialHistory,
        CancellationToken cancellationToken = default)
    {
        var strategy = db.Database.CreateExecutionStrategy();
        await strategy.ExecuteAsync(async () =>
        {
            await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

            await db.Set<Animal>().AddAsync(animal, cancellationToken);
            await db.SaveChangesAsync(cancellationToken);

            initialHistory.AnimalId = animal.Id;
            await db.Set<AnimalHistory>().AddAsync(initialHistory, cancellationToken);
            await db.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);
        });
    }

    public async Task<IReadOnlyList<AnimalHistoryRecord>> ListHistoryAsync(
        int organizationId,
        int animalId,
        CancellationToken cancellationToken = default)
    {
        var rows = await db.Set<AnimalHistory>()
            .AsNoTracking()
            .Where(h => h.AnimalId == animalId && h.Animal.OrganizationId == organizationId)
            .OrderByDescending(h => h.EventDateUtc)
            .ThenByDescending(h => h.Id)
            .Select(h => new
            {
                History = h,
                ChangedByUserName = db.Set<ApplicationUser>()
                    .Where(u => u.Id == h.ChangedByUserId)
                    .Select(u => u.FullName)
                    .FirstOrDefault()
            })
            .ToListAsync(cancellationToken);

        return rows.Select(r => new AnimalHistoryRecord(r.History, r.ChangedByUserName)).ToList();
    }

    public async Task AddHistoryEventAsync(
        AnimalHistory history,
        CancellationToken cancellationToken = default)
    {
        await db.Set<AnimalHistory>().AddAsync(history, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task ChangeStatusWithHistoryAsync(
        Animal animal,
        AnimalHistory statusHistory,
        CancellationToken cancellationToken = default)
    {
        var strategy = db.Database.CreateExecutionStrategy();
        await strategy.ExecuteAsync(async () =>
        {
            await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

            await db.Set<AnimalHistory>().AddAsync(statusHistory, cancellationToken);
            await db.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);
        });
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
        db.SaveChangesAsync(cancellationToken);
}
