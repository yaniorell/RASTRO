using Microsoft.EntityFrameworkCore;
using Rastro.API.Infrastructure.Persistence;
using Rastro.API.Modules.Animals.Entities;

namespace Rastro.API.Modules.Animals.Services;

public sealed class EfSpeciesStore(AppDbContext db) : ISpeciesStore
{
    public async Task<(IReadOnlyList<Species> Items, int Total)> ListAsync(
        string? search,
        bool? isActive,
        int skip,
        int take,
        CancellationToken cancellationToken = default)
    {
        var query = db.Set<Species>().AsNoTracking().AsQueryable();

        if (isActive.HasValue)
        {
            query = query.Where(s => s.IsActive == isActive.Value);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(s =>
                s.CommonName.Contains(term) ||
                (s.ScientificName != null && s.ScientificName.Contains(term)));
        }

        var total = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(s => s.CommonName)
            .ThenBy(s => s.Id)
            .Skip(skip)
            .Take(take)
            .ToListAsync(cancellationToken);

        return (items, total);
    }

    public Task<Species?> FindByIdAsync(int id, CancellationToken cancellationToken = default) =>
        db.Set<Species>().FirstOrDefaultAsync(s => s.Id == id, cancellationToken);

    public Task<bool> ExistsCommonNameAsync(
        string commonName,
        int? excludeId = null,
        CancellationToken cancellationToken = default)
    {
        var normalized = commonName.ToLower();
        return db.Set<Species>().AsNoTracking().AnyAsync(
            s => s.CommonName.ToLower() == normalized && (!excludeId.HasValue || s.Id != excludeId.Value),
            cancellationToken);
    }

    public Task<bool> ExistsScientificNameAsync(
        string scientificName,
        int? excludeId = null,
        CancellationToken cancellationToken = default)
    {
        var normalized = scientificName.ToLower();
        return db.Set<Species>().AsNoTracking().AnyAsync(
            s => s.ScientificName != null
                 && s.ScientificName.ToLower() == normalized
                 && (!excludeId.HasValue || s.Id != excludeId.Value),
            cancellationToken);
    }

    public async Task AddAsync(Species species, CancellationToken cancellationToken = default) =>
        await db.Set<Species>().AddAsync(species, cancellationToken);

    public Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
        db.SaveChangesAsync(cancellationToken);
}
