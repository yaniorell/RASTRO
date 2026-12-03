using Rastro.API.Modules.Animals.DTOs;
using Rastro.API.Modules.Animals.Entities;
using Rastro.API.Modules.Animals.Services;
using Rastro.API.Shared.Constants;
using Rastro.API.Shared.Exceptions;
using Rastro.API.Shared.Interfaces;
using Rastro.API.Shared.Responses;

namespace Rastro.Tests.Unit.Animals;

public sealed class SpeciesServiceTests
{
    private sealed class FakeDateTimeProvider(DateTime utcNow) : IDateTimeProvider
    {
        public DateTime UtcNow { get; set; } = utcNow;
    }

    private sealed class FakeCurrentUserService(params string[] globalRoles) : ICurrentUserService
    {
        public int? UserId => 1;
        public string? Email => "test@rastro.org";
        public string? FullName => "Usuario Prueba";
        public bool IsAuthenticated => true;
        public IReadOnlyCollection<string> GlobalRoles => globalRoles;
        public bool IsInGlobalRole(string role) => globalRoles.Contains(role, StringComparer.Ordinal);
    }

    private sealed class InMemorySpeciesStore : ISpeciesStore
    {
        private readonly List<Species> _items = [];
        private int _nextId = 1;

        public void Seed(params Species[] species)
        {
            foreach (var item in species)
            {
                if (item.Id == 0)
                {
                    item.Id = _nextId++;
                }
                else if (item.Id >= _nextId)
                {
                    _nextId = item.Id + 1;
                }

                _items.Add(item);
            }
        }

        public Task<(IReadOnlyList<Species> Items, int Total)> ListAsync(
            string? search,
            bool? isActive,
            int skip,
            int take,
            CancellationToken cancellationToken = default)
        {
            IEnumerable<Species> query = _items;

            if (isActive.HasValue)
            {
                query = query.Where(s => s.IsActive == isActive.Value);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(s =>
                    s.CommonName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    (s.ScientificName is not null && s.ScientificName.Contains(term, StringComparison.OrdinalIgnoreCase)));
            }

            var ordered = query
                .OrderBy(s => s.CommonName, StringComparer.OrdinalIgnoreCase)
                .ThenBy(s => s.Id)
                .ToList();

            IReadOnlyList<Species> page = ordered.Skip(skip).Take(take).ToList();
            return Task.FromResult((page, ordered.Count));
        }

        public Task<Species?> FindByIdAsync(int id, CancellationToken cancellationToken = default) =>
            Task.FromResult(_items.FirstOrDefault(s => s.Id == id));

        public Task<bool> ExistsCommonNameAsync(
            string commonName,
            int? excludeId = null,
            CancellationToken cancellationToken = default) =>
            Task.FromResult(_items.Any(s =>
                string.Equals(s.CommonName, commonName, StringComparison.OrdinalIgnoreCase) &&
                (!excludeId.HasValue || s.Id != excludeId.Value)));

        public Task<bool> ExistsScientificNameAsync(
            string scientificName,
            int? excludeId = null,
            CancellationToken cancellationToken = default) =>
            Task.FromResult(_items.Any(s =>
                s.ScientificName is not null &&
                string.Equals(s.ScientificName, scientificName, StringComparison.OrdinalIgnoreCase) &&
                (!excludeId.HasValue || s.Id != excludeId.Value)));

        public Task AddAsync(Species species, CancellationToken cancellationToken = default)
        {
            species.Id = _nextId++;
            _items.Add(species);
            return Task.CompletedTask;
        }

        public Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
            Task.CompletedTask;
    }

    private static SpeciesService CreateService(
        InMemorySpeciesStore store,
        string[]? roles = null,
        DateTime? now = null) =>
        new(
            store,
            new FakeCurrentUserService(roles ?? [Roles.Citizen]),
            new FakeDateTimeProvider(now ?? new DateTime(2026, 12, 2, 12, 0, 0, DateTimeKind.Utc)));

    [Fact]
    public async Task ListAsync_ForRegularUser_ShouldReturnOnlyActiveSpeciesAndSupportSearchAndPaging()
    {
        var store = new InMemorySpeciesStore();
        store.Seed(
            new Species { CommonName = "Tapir amazónico", ScientificName = "Tapirus terrestris", IsActive = true },
            new Species { CommonName = "Jaguar", ScientificName = "Panthera onca", IsActive = true },
            new Species { CommonName = "Paraba azul", ScientificName = "Anodorhynchus hyacinthinus", IsActive = false });

        var service = CreateService(store, [Roles.OrganizationAdmin]);

        var allActive = await service.ListAsync(null, null, new PaginationQuery { Pagina = 1, TamanoPagina = 10 });
        Assert.Equal(2, allActive.Total);
        Assert.Equal(["Jaguar", "Tapir amazónico"], allActive.Items.Select(x => x.NombreComun).ToArray());

        var searchByScientific = await service.ListAsync("Panthera", null, new PaginationQuery());
        Assert.Single(searchByScientific.Items);
        Assert.Equal("Jaguar", searchByScientific.Items[0].NombreComun);
    }

    [Fact]
    public async Task ListAsync_ForRegularUserRequestingInactive_ShouldThrowForbidden()
    {
        var store = new InMemorySpeciesStore();
        var service = CreateService(store, [Roles.Citizen]);

        await Assert.ThrowsAsync<ForbiddenException>(() =>
            service.ListAsync(null, activo: false, new PaginationQuery()));
    }

    [Fact]
    public async Task ListAsync_ForPlatformAdmin_ShouldFilterActiveAndInactiveSpecies()
    {
        var store = new InMemorySpeciesStore();
        store.Seed(
            new Species { CommonName = "Capibara", IsActive = true },
            new Species { CommonName = "Puma", IsActive = false });

        var service = CreateService(store, [Roles.PlatformAdmin]);

        var all = await service.ListAsync(null, null, new PaginationQuery());
        Assert.Equal(2, all.Total);

        var inactiveOnly = await service.ListAsync(null, activo: false, new PaginationQuery());
        Assert.Single(inactiveOnly.Items);
        Assert.Equal("Puma", inactiveOnly.Items[0].NombreComun);
        Assert.False(inactiveOnly.Items[0].Activo);
    }

    [Fact]
    public async Task CreateAsync_ShouldTrimFieldsAndAssignActiveStatus()
    {
        var store = new InMemorySpeciesStore();
        var now = new DateTime(2026, 12, 2, 15, 30, 0, DateTimeKind.Utc);
        var service = CreateService(store, [Roles.PlatformAdmin], now);

        var created = await service.CreateAsync(new EspecieRequest
        {
            NombreComun = "  Oso bandera  ",
            NombreCientifico = "  Myrmecophaga tridactyla  "
        });

        Assert.Equal(1, created.IdEspecie);
        Assert.Equal("Oso bandera", created.NombreComun);
        Assert.Equal("Myrmecophaga tridactyla", created.NombreCientifico);
        Assert.True(created.Activo);
        Assert.Equal(now, created.FechaCreacion);
    }

    [Fact]
    public async Task CreateAsync_ShouldRejectDuplicateCommonOrScientificName()
    {
        var store = new InMemorySpeciesStore();
        store.Seed(new Species
        {
            CommonName = "Mono capuchino",
            ScientificName = "Sapajus apella",
            IsActive = true
        });
        var service = CreateService(store, [Roles.PlatformAdmin]);

        await Assert.ThrowsAsync<ConflictException>(() =>
            service.CreateAsync(new EspecieRequest
            {
                NombreComun = "mono capuchino",
                NombreCientifico = null
            }));

        await Assert.ThrowsAsync<ConflictException>(() =>
            service.CreateAsync(new EspecieRequest
            {
                NombreComun = "Otro nombre",
                NombreCientifico = "SAPAJUS APELLA"
            }));

        // Múltiples especies sin nombre científico deben permitirse
        var withoutScientific = await service.CreateAsync(new EspecieRequest
        {
            NombreComun = "Tortuga de río",
            NombreCientifico = "   "
        });
        Assert.Null(withoutScientific.NombreCientifico);
    }

    [Fact]
    public async Task UpdateAsync_ShouldUpdateAndExcludeSelfFromDuplicateCheck()
    {
        var store = new InMemorySpeciesStore();
        store.Seed(
            new Species { Id = 1, CommonName = "Tucán toco", ScientificName = "Ramphastos toco", IsActive = true },
            new Species { Id = 2, CommonName = "Caimán yacaré", ScientificName = "Caiman yacare", IsActive = true });

        var updatedAt = new DateTime(2026, 12, 2, 18, 0, 0, DateTimeKind.Utc);
        var service = CreateService(store, [Roles.PlatformAdmin], updatedAt);

        var updated = await service.UpdateAsync(1, new EspecieRequest
        {
            NombreComun = "Tucán toco grande",
            NombreCientifico = "Ramphastos toco"
        });

        Assert.Equal("Tucán toco grande", updated.NombreComun);
        Assert.Equal(updatedAt, updated.FechaActualizacion);

        await Assert.ThrowsAsync<ConflictException>(() =>
            service.UpdateAsync(1, new EspecieRequest
            {
                NombreComun = "Caimán yacaré",
                NombreCientifico = "Ramphastos toco"
            }));
    }

    [Fact]
    public async Task SetActiveAsync_ShouldDeactivateAndReactivateSpecies()
    {
        var store = new InMemorySpeciesStore();
        store.Seed(new Species { Id = 1, CommonName = "Peta de río", IsActive = true });
        var dateProvider = new FakeDateTimeProvider(new DateTime(2026, 12, 2, 19, 0, 0, DateTimeKind.Utc));
        var service = new SpeciesService(store, new FakeCurrentUserService(Roles.PlatformAdmin), dateProvider);

        var deactivated = await service.SetActiveAsync(1, new EspecieActivaRequest { Activo = false });
        Assert.False(deactivated.Activo);
        Assert.Equal(dateProvider.UtcNow, deactivated.FechaActualizacion);

        dateProvider.UtcNow = dateProvider.UtcNow.AddHours(1);
        var reactivated = await service.SetActiveAsync(1, new EspecieActivaRequest { Activo = true });
        Assert.True(reactivated.Activo);
        Assert.Equal(dateProvider.UtcNow, reactivated.FechaActualizacion);
    }

    [Fact]
    public async Task Operations_WhenSpeciesDoesNotExist_ShouldThrowNotFound()
    {
        var store = new InMemorySpeciesStore();
        var service = CreateService(store, [Roles.PlatformAdmin]);

        await Assert.ThrowsAsync<NotFoundException>(() => service.GetByIdAsync(999));
        await Assert.ThrowsAsync<NotFoundException>(() =>
            service.UpdateAsync(999, new EspecieRequest { NombreComun = "Inexistente" }));
        await Assert.ThrowsAsync<NotFoundException>(() =>
            service.SetActiveAsync(999, new EspecieActivaRequest { Activo = false }));
    }
}
