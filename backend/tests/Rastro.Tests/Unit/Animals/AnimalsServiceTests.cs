using Rastro.API.Modules.Animals;
using Rastro.API.Modules.Animals.DTOs;
using Rastro.API.Modules.Animals.Entities;
using Rastro.API.Modules.Animals.Services;
using Rastro.API.Shared.Constants;
using Rastro.API.Shared.Exceptions;
using Rastro.API.Shared.Interfaces;
using Rastro.API.Shared.Responses;

namespace Rastro.Tests.Unit.Animals;

public sealed class AnimalsServiceTests
{
    private sealed class FakeDateTimeProvider(DateTime utcNow) : IDateTimeProvider
    {
        public DateTime UtcNow { get; set; } = utcNow;
    }

    private sealed class FakeCurrentUserService(int? userId = 10) : ICurrentUserService
    {
        public int? UserId => userId;
        public string? Email => "vet@rastro.org";
        public string? FullName => "Dra. Sofía Prado";
        public bool IsAuthenticated => userId.HasValue;
        public IReadOnlyCollection<string> GlobalRoles => [Roles.Citizen];
        public bool IsInGlobalRole(string role) => role == Roles.Citizen;
    }

    private sealed class InMemoryAnimalsStore : IAnimalsStore
    {
        private readonly HashSet<int> _organizations = [1, 2];
        private readonly List<Species> _species = [];
        private readonly Dictionary<int, string> _users = new() { [10] = "Dra. Sofía Prado" };
        public List<Animal> Animals { get; } = [];
        public List<AnimalHistory> Histories { get; } = [];
        private int _nextAnimalId = 1;
        private int _nextHistoryId = 1;

        public void SeedSpecies(params Species[] species) => _species.AddRange(species);

        public void SeedAnimal(Animal animal)
        {
            if (animal.Id == 0)
            {
                animal.Id = _nextAnimalId++;
            }
            else if (animal.Id >= _nextAnimalId)
            {
                _nextAnimalId = animal.Id + 1;
            }

            if (animal.SpeciesId.HasValue && animal.Species is null)
            {
                animal.Species = _species.FirstOrDefault(s => s.Id == animal.SpeciesId.Value);
            }

            Animals.Add(animal);
        }

        public Task<bool> OrganizationExistsAsync(int organizationId, CancellationToken cancellationToken = default) =>
            Task.FromResult(_organizations.Contains(organizationId));

        public Task<Species?> FindSpeciesByIdAsync(int speciesId, CancellationToken cancellationToken = default) =>
            Task.FromResult(_species.FirstOrDefault(s => s.Id == speciesId));

        public Task<string?> FindUserFullNameAsync(int userId, CancellationToken cancellationToken = default) =>
            Task.FromResult(_users.GetValueOrDefault(userId));

        public Task<(IReadOnlyList<AnimalRecord> Items, int Total)> ListAsync(
            int organizationId,
            string? search,
            int? speciesId,
            string? generalStatus,
            bool includeVoided,
            int skip,
            int take,
            CancellationToken cancellationToken = default)
        {
            IEnumerable<Animal> query = Animals.Where(a => a.OrganizationId == organizationId);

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
                    (a.InternalCode is not null && a.InternalCode.Contains(term, StringComparison.OrdinalIgnoreCase)) ||
                    (a.Name is not null && a.Name.Contains(term, StringComparison.OrdinalIgnoreCase)));
            }

            var ordered = query
                .OrderByDescending(a => a.AdmissionDate)
                .ThenByDescending(a => a.Id)
                .ToList();

            IReadOnlyList<AnimalRecord> page = ordered
                .Skip(skip)
                .Take(take)
                .Select(a =>
                {
                    var species = a.SpeciesId.HasValue ? _species.FirstOrDefault(s => s.Id == a.SpeciesId.Value) : null;
                    var voidedBy = a.VoidedByUserId.HasValue ? _users.GetValueOrDefault(a.VoidedByUserId.Value) : null;
                    return new AnimalRecord(a, voidedBy, species?.CommonName, species?.ScientificName);
                })
                .ToList();

            return Task.FromResult((page, ordered.Count));
        }

        public Task<AnimalRecord?> FindByIdAsync(
            int organizationId,
            int animalId,
            CancellationToken cancellationToken = default)
        {
            var animal = Animals.FirstOrDefault(a => a.Id == animalId && a.OrganizationId == organizationId);
            if (animal is null)
            {
                return Task.FromResult<AnimalRecord?>(null);
            }

            var species = animal.SpeciesId.HasValue ? _species.FirstOrDefault(s => s.Id == animal.SpeciesId.Value) : null;
            var voidedBy = animal.VoidedByUserId.HasValue ? _users.GetValueOrDefault(animal.VoidedByUserId.Value) : null;
            return Task.FromResult<AnimalRecord?>(new AnimalRecord(animal, voidedBy, species?.CommonName, species?.ScientificName));
        }

        public Task<bool> ExistsInternalCodeAsync(
            int organizationId,
            string internalCode,
            int? excludeAnimalId = null,
            CancellationToken cancellationToken = default) =>
            Task.FromResult(Animals.Any(a =>
                a.OrganizationId == organizationId &&
                a.InternalCode is not null &&
                string.Equals(a.InternalCode, internalCode, StringComparison.OrdinalIgnoreCase) &&
                (!excludeAnimalId.HasValue || a.Id != excludeAnimalId.Value)));

        public Task CreateWithInitialHistoryAsync(
            Animal animal,
            AnimalHistory initialHistory,
            CancellationToken cancellationToken = default)
        {
            animal.Id = _nextAnimalId++;
            Animals.Add(animal);

            initialHistory.Id = _nextHistoryId++;
            initialHistory.AnimalId = animal.Id;
            Histories.Add(initialHistory);

            return Task.CompletedTask;
        }

        public bool ThrowOnStatusChangeTransaction { get; set; }

        public Task<IReadOnlyList<AnimalHistoryRecord>> ListHistoryAsync(
            int organizationId,
            int animalId,
            CancellationToken cancellationToken = default)
        {
            var animalIds = Animals
                .Where(a => a.OrganizationId == organizationId)
                .Select(a => a.Id)
                .ToHashSet();

            IReadOnlyList<AnimalHistoryRecord> items = Histories
                .Where(h => h.AnimalId == animalId && animalIds.Contains(h.AnimalId))
                .OrderByDescending(h => h.EventDateUtc)
                .ThenByDescending(h => h.Id)
                .Select(h => new AnimalHistoryRecord(h, _users.GetValueOrDefault(h.ChangedByUserId)))
                .ToList();

            return Task.FromResult(items);
        }

        public Task AddHistoryEventAsync(
            AnimalHistory history,
            CancellationToken cancellationToken = default)
        {
            history.Id = _nextHistoryId++;
            Histories.Add(history);
            return Task.CompletedTask;
        }

        public Task ChangeStatusWithHistoryAsync(
            Animal animal,
            AnimalHistory statusHistory,
            CancellationToken cancellationToken = default)
        {
            if (ThrowOnStatusChangeTransaction)
            {
                // Simula rollback de transacción en BD cuando falla el guardado.
                animal.GeneralStatus = statusHistory.PreviousStatus ?? animal.GeneralStatus;
                throw new InvalidOperationException("Simulated database transaction failure.");
            }

            statusHistory.Id = _nextHistoryId++;
            Histories.Add(statusHistory);
            return Task.CompletedTask;
        }

        public Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
            Task.CompletedTask;
    }

    private static AnimalsService CreateService(
        InMemoryAnimalsStore store,
        int? userId = 10,
        DateTime? now = null) =>
        new(
            store,
            new FakeCurrentUserService(userId),
            new FakeDateTimeProvider(now ?? new DateTime(2026, 12, 2, 12, 0, 0, DateTimeKind.Utc)));

    [Fact]
    public async Task ListAsync_ShouldFilterByOrgSearchSpeciesStatusAndExcludeVoidedByDefault()
    {
        var store = new InMemoryAnimalsStore();
        store.SeedSpecies(
            new Species { Id = 1, CommonName = "Tapir", IsActive = true },
            new Species { Id = 2, CommonName = "Paraba", IsActive = true });

        store.SeedAnimal(new Animal
        {
            OrganizationId = 1,
            SpeciesId = 1,
            InternalCode = "TAP-01",
            Name = "Kiri",
            Sex = "hembra",
            AdmissionDate = new DateOnly(2026, 11, 10),
            GeneralStatus = "bajo_gestion",
            IsVoided = false
        });
        store.SeedAnimal(new Animal
        {
            OrganizationId = 1,
            SpeciesId = 2,
            InternalCode = "PAR-02",
            Name = "Roja",
            Sex = "desconocido",
            AdmissionDate = new DateOnly(2026, 11, 12),
            GeneralStatus = "en_rehabilitacion",
            IsVoided = false
        });
        store.SeedAnimal(new Animal
        {
            OrganizationId = 1,
            SpeciesId = 1,
            InternalCode = "TAP-ERR",
            Name = "Anulado",
            Sex = "macho",
            AdmissionDate = new DateOnly(2026, 11, 15),
            GeneralStatus = "bajo_gestion",
            IsVoided = true,
            VoidReason = "Registro duplicado"
        });
        store.SeedAnimal(new Animal
        {
            OrganizationId = 2,
            SpeciesId = 1,
            InternalCode = "ORG2-01",
            Name = "Ajeno",
            Sex = "macho",
            AdmissionDate = new DateOnly(2026, 11, 20),
            GeneralStatus = "bajo_gestion",
            IsVoided = false
        });

        var service = CreateService(store);

        var defaultList = await service.ListAsync(1, new AnimalListQuery(), new PaginationQuery());
        Assert.Equal(2, defaultList.Total);
        Assert.Equal(["PAR-02", "TAP-01"], defaultList.Items.Select(a => a.CodigoInterno!).ToArray());

        var withVoided = await service.ListAsync(
            1,
            new AnimalListQuery { IncluirAnulados = true },
            new PaginationQuery());
        Assert.Equal(3, withVoided.Total);

        var filtered = await service.ListAsync(
            1,
            new AnimalListQuery { Search = "Kiri", IdEspecie = 1, EstadoGeneral = "bajo_gestion" },
            new PaginationQuery());
        Assert.Single(filtered.Items);
        Assert.Equal("TAP-01", filtered.Items[0].CodigoInterno);
    }

    [Fact]
    public async Task CreateAsync_ShouldPersistAnimalAndInitialHistoryEvent()
    {
        var store = new InMemoryAnimalsStore();
        store.SeedSpecies(new Species { Id = 1, CommonName = "Tapir amazónico", ScientificName = "Tapirus terrestris", IsActive = true });
        var now = new DateTime(2026, 12, 2, 16, 0, 0, DateTimeKind.Utc);
        var service = CreateService(store, userId: 10, now: now);

        var created = await service.CreateAsync(1, new AnimalRequest
        {
            IdEspecie = 1,
            CodigoInterno = "  TAP-001  ",
            Nombre = "  Kiri  ",
            Sexo = "HEMBRA",
            EdadAproximada = "Juvenil",
            FechaIngreso = new DateOnly(2026, 12, 1),
            OrigenIngreso = "Rescate en carretera",
            DescripcionRescate = "Hallado desorientado en zona norte."
        });

        Assert.Equal(1, created.IdAnimal);
        Assert.Equal(1, created.IdOrganizacion);
        Assert.Equal("Tapir amazónico", created.NombreEspecie);
        Assert.Equal("Tapirus terrestris", created.NombreCientifico);
        Assert.Null(store.Animals[0].Species);
        Assert.Equal("TAP-001", created.CodigoInterno);
        Assert.Equal("Kiri", created.Nombre);
        Assert.Equal("hembra", created.Sexo);
        Assert.Equal("bajo_gestion", created.EstadoGeneral);
        Assert.False(created.Anulado);

        var history = Assert.Single(store.Histories);
        Assert.Equal(created.IdAnimal, history.AnimalId);
        Assert.Equal(AnimalCatalog.StatusChange, history.EventType);
        Assert.Null(history.PreviousStatus);
        Assert.Equal("bajo_gestion", history.NewStatus);
        Assert.Equal(10, history.ChangedByUserId);
        Assert.Equal(now, history.EventDateUtc);
    }

    [Fact]
    public async Task CreateAsync_ShouldValidateSexFutureDateSpeciesAndDuplicateInternalCode()
    {
        var store = new InMemoryAnimalsStore();
        store.SeedSpecies(
            new Species { Id = 1, CommonName = "Activa", IsActive = true },
            new Species { Id = 2, CommonName = "Inactiva", IsActive = false });
        store.SeedAnimal(new Animal
        {
            OrganizationId = 1,
            InternalCode = "DUP-01",
            Sex = "macho",
            AdmissionDate = new DateOnly(2026, 11, 1),
            GeneralStatus = "bajo_gestion"
        });

        var service = CreateService(store, now: new DateTime(2026, 12, 2, 12, 0, 0, DateTimeKind.Utc));

        // Sexo inválido
        await Assert.ThrowsAsync<BadRequestException>(() => service.CreateAsync(1, new AnimalRequest
        {
            Sexo = "invalido",
            FechaIngreso = new DateOnly(2026, 12, 1)
        }));

        // Fecha futura (mañana UTC)
        await Assert.ThrowsAsync<BadRequestException>(() => service.CreateAsync(1, new AnimalRequest
        {
            Sexo = "macho",
            FechaIngreso = new DateOnly(2026, 12, 3)
        }));

        // Especie inexistente
        await Assert.ThrowsAsync<NotFoundException>(() => service.CreateAsync(1, new AnimalRequest
        {
            IdEspecie = 999,
            Sexo = "macho",
            FechaIngreso = new DateOnly(2026, 12, 1)
        }));

        // Especie inactiva
        await Assert.ThrowsAsync<BadRequestException>(() => service.CreateAsync(1, new AnimalRequest
        {
            IdEspecie = 2,
            Sexo = "macho",
            FechaIngreso = new DateOnly(2026, 12, 1)
        }));

        // Código interno duplicado en misma organización
        await Assert.ThrowsAsync<ConflictException>(() => service.CreateAsync(1, new AnimalRequest
        {
            CodigoInterno = "dup-01",
            Sexo = "macho",
            FechaIngreso = new DateOnly(2026, 12, 1)
        }));

        // Fecha de hoy (UTC) debe ser aceptada
        var todayAnimal = await service.CreateAsync(1, new AnimalRequest
        {
            CodigoInterno = "HOY-01",
            Sexo = "macho",
            FechaIngreso = new DateOnly(2026, 12, 2)
        });
        Assert.Equal(new DateOnly(2026, 12, 2), todayAnimal.FechaIngreso);

        // Fecha pasada debe ser aceptada
        var pastAnimal = await service.CreateAsync(1, new AnimalRequest
        {
            CodigoInterno = "PAS-01",
            Sexo = "hembra",
            FechaIngreso = new DateOnly(2026, 11, 20)
        });
        Assert.Equal(new DateOnly(2026, 11, 20), pastAnimal.FechaIngreso);
    }

    [Fact]
    public async Task UpdateAsync_ShouldUpdateIdentificationWithoutChangingGeneralStatus()
    {
        var store = new InMemoryAnimalsStore();
        store.SeedSpecies(new Species { Id = 1, CommonName = "Mono", IsActive = true });
        store.SeedAnimal(new Animal
        {
            Id = 5,
            OrganizationId = 1,
            InternalCode = "MON-05",
            Name = "Tunari",
            Sex = "macho",
            AdmissionDate = new DateOnly(2026, 11, 1),
            GeneralStatus = "en_rehabilitacion",
            IsVoided = false
        });

        var updatedAt = new DateTime(2026, 12, 2, 18, 0, 0, DateTimeKind.Utc);
        var service = CreateService(store, now: updatedAt);

        var updated = await service.UpdateAsync(1, 5, new AnimalRequest
        {
            IdEspecie = 1,
            CodigoInterno = "MON-05",
            Nombre = "Tunari II",
            Sexo = "macho",
            EdadAproximada = "Adulto",
            FechaIngreso = new DateOnly(2026, 11, 2),
            OrigenIngreso = "Entrega voluntaria",
            DescripcionRescate = "Actualizado"
        });

        Assert.Equal("Tunari II", updated.Nombre);
        Assert.Equal("en_rehabilitacion", updated.EstadoGeneral);
        Assert.Equal(updatedAt, updated.FechaActualizacion);
    }

    [Fact]
    public async Task VoidAsync_ShouldLogicallyVoidAnimalAndBlockSubsequentOperations()
    {
        var store = new InMemoryAnimalsStore();
        store.SeedAnimal(new Animal
        {
            Id = 7,
            OrganizationId = 1,
            Name = "Error",
            Sex = "desconocido",
            AdmissionDate = new DateOnly(2026, 12, 1),
            GeneralStatus = "bajo_gestion",
            IsVoided = false
        });

        var voidedAt = new DateTime(2026, 12, 2, 20, 0, 0, DateTimeKind.Utc);
        var service = CreateService(store, userId: 10, now: voidedAt);

        var voided = await service.VoidAsync(1, 7, new AnularAnimalRequest { Motivo = "  Registro duplicado por error  " });
        Assert.True(voided.Anulado);
        Assert.Equal("Registro duplicado por error", voided.MotivoAnulacion);
        Assert.Equal(voidedAt, voided.FechaAnulacion);
        Assert.Equal(10, voided.IdUsuarioAnulacion);
        Assert.Equal("Dra. Sofía Prado", voided.NombreUsuarioAnulacion);

        // No debe permitir editar ni volver a anular un animal anulado
        await Assert.ThrowsAsync<ConflictException>(() => service.UpdateAsync(1, 7, new AnimalRequest
        {
            Sexo = "macho",
            FechaIngreso = new DateOnly(2026, 12, 1)
        }));
        await Assert.ThrowsAsync<ConflictException>(() =>
            service.VoidAsync(1, 7, new AnularAnimalRequest { Motivo = "Otro motivo" }));
    }

    [Fact]
    public async Task Operations_WhenAnimalDoesNotExistOrBelongsToAnotherOrganization_ShouldThrowNotFound()
    {
        var store = new InMemoryAnimalsStore();
        store.SeedAnimal(new Animal
        {
            Id = 99,
            OrganizationId = 2,
            Name = "De otra org",
            Sex = "hembra",
            AdmissionDate = new DateOnly(2026, 12, 1),
            GeneralStatus = "bajo_gestion"
        });

        var service = CreateService(store);

        // Inexistente
        await Assert.ThrowsAsync<NotFoundException>(() => service.GetByIdAsync(1, 500));

        // Pertenece a organización 2, consultado desde organización 1
        await Assert.ThrowsAsync<NotFoundException>(() => service.GetByIdAsync(1, 99));
        await Assert.ThrowsAsync<NotFoundException>(() => service.UpdateAsync(1, 99, new AnimalRequest
        {
            Sexo = "hembra",
            FechaIngreso = new DateOnly(2026, 12, 1)
        }));
        await Assert.ThrowsAsync<NotFoundException>(() =>
            service.VoidAsync(1, 99, new AnularAnimalRequest { Motivo = "Intento indebido" }));
        await Assert.ThrowsAsync<NotFoundException>(() => service.ListHistoryAsync(1, 99));
        await Assert.ThrowsAsync<NotFoundException>(() =>
            service.AddGeneralEventAsync(1, 99, new EventoGeneralRequest { Descripcion = "Nota ajena" }));
        await Assert.ThrowsAsync<NotFoundException>(() =>
            service.ChangeStatusAsync(1, 99, new CambiarEstadoAnimalRequest
            {
                EstadoNuevo = "en_rehabilitacion",
                Descripcion = "Intento ajeno"
            }));
    }

    [Fact]
    public async Task ListHistoryAsync_ShouldReturnEventsInDescendingChronologicalOrderAndRejectMissingAnimal()
    {
        var store = new InMemoryAnimalsStore();
        store.SeedAnimal(new Animal
        {
            Id = 1,
            OrganizationId = 1,
            Sex = "hembra",
            AdmissionDate = new DateOnly(2026, 12, 1),
            GeneralStatus = "bajo_gestion"
        });
        store.Histories.AddRange(
            new AnimalHistory
            {
                Id = 1,
                AnimalId = 1,
                EventType = AnimalCatalog.StatusChange,
                PreviousStatus = null,
                NewStatus = "bajo_gestion",
                Description = "Ingreso inicial",
                EventDateUtc = new DateTime(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc),
                ChangedByUserId = 10,
                CreatedAtUtc = new DateTime(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc)
            },
            new AnimalHistory
            {
                Id = 2,
                AnimalId = 1,
                EventType = AnimalCatalog.GeneralEvent,
                Description = "Traslado a área de observación",
                EventDateUtc = new DateTime(2026, 12, 2, 9, 0, 0, DateTimeKind.Utc),
                ChangedByUserId = 10,
                CreatedAtUtc = new DateTime(2026, 12, 2, 9, 0, 0, DateTimeKind.Utc)
            });

        var service = CreateService(store);

        var history = await service.ListHistoryAsync(1, 1);
        Assert.Equal(2, history.Count);
        Assert.Equal(2, history[0].IdHistorial);
        Assert.Equal(AnimalCatalog.GeneralEvent, history[0].TipoEvento);
        Assert.Equal("Dra. Sofía Prado", history[0].NombreUsuario);
        Assert.Equal(1, history[1].IdHistorial);

        await Assert.ThrowsAsync<NotFoundException>(() => service.ListHistoryAsync(1, 999));
    }

    [Fact]
    public async Task AddGeneralEventAsync_ShouldRecordEventAndRejectEmptyDescriptionOrVoidedAnimal()
    {
        var store = new InMemoryAnimalsStore();
        store.SeedAnimal(new Animal
        {
            Id = 1,
            OrganizationId = 1,
            Sex = "macho",
            AdmissionDate = new DateOnly(2026, 12, 1),
            GeneralStatus = "bajo_gestion",
            IsVoided = false
        });
        store.SeedAnimal(new Animal
        {
            Id = 2,
            OrganizationId = 1,
            Sex = "macho",
            AdmissionDate = new DateOnly(2026, 12, 1),
            GeneralStatus = "bajo_gestion",
            IsVoided = true,
            VoidReason = "Duplicado"
        });

        var now = new DateTime(2026, 12, 2, 14, 0, 0, DateTimeKind.Utc);
        var service = CreateService(store, userId: 10, now: now);

        var created = await service.AddGeneralEventAsync(1, 1, new EventoGeneralRequest
        {
            Descripcion = "  Se asignó código de identificación físico.  "
        });

        Assert.Equal(AnimalCatalog.GeneralEvent, created.TipoEvento);
        Assert.Null(created.EstadoAnterior);
        Assert.Null(created.EstadoNuevo);
        Assert.Equal("Se asignó código de identificación físico.", created.Descripcion);
        Assert.Equal(10, created.IdUsuario);
        Assert.Equal("Dra. Sofía Prado", created.NombreUsuario);
        Assert.Equal(now, created.FechaEvento);

        // Descripción vacía o muy corta
        await Assert.ThrowsAsync<BadRequestException>(() =>
            service.AddGeneralEventAsync(1, 1, new EventoGeneralRequest { Descripcion = "   " }));

        // Animal anulado
        await Assert.ThrowsAsync<ConflictException>(() =>
            service.AddGeneralEventAsync(1, 2, new EventoGeneralRequest { Descripcion = "Nota en anulado" }));
    }

    [Fact]
    public async Task ChangeStatusAsync_ShouldUpdateStatusCreateHistoryAndValidateTransitions()
    {
        var store = new InMemoryAnimalsStore();
        store.SeedAnimal(new Animal
        {
            Id = 1,
            OrganizationId = 1,
            Sex = "hembra",
            AdmissionDate = new DateOnly(2026, 12, 1),
            GeneralStatus = "bajo_gestion",
            IsVoided = false
        });
        store.SeedAnimal(new Animal
        {
            Id = 2,
            OrganizationId = 1,
            Sex = "macho",
            AdmissionDate = new DateOnly(2026, 12, 1),
            GeneralStatus = "bajo_gestion",
            IsVoided = true,
            VoidReason = "Error"
        });

        var now = new DateTime(2026, 12, 2, 17, 0, 0, DateTimeKind.Utc);
        var service = CreateService(store, userId: 10, now: now);

        var updated = await service.ChangeStatusAsync(1, 1, new CambiarEstadoAnimalRequest
        {
            EstadoNuevo = "EN_REHABILITACION",
            Descripcion = "  Ingresa a etapa de recuperación.  "
        });

        Assert.Equal("en_rehabilitacion", updated.EstadoGeneral);
        Assert.Equal(now, updated.FechaActualizacion);

        var history = Assert.Single(store.Histories);
        Assert.Equal(AnimalCatalog.StatusChange, history.EventType);
        Assert.Equal("bajo_gestion", history.PreviousStatus);
        Assert.Equal("en_rehabilitacion", history.NewStatus);
        Assert.Equal("Ingresa a etapa de recuperación.", history.Description);
        Assert.Equal(10, history.ChangedByUserId);
        Assert.Equal(now, history.EventDateUtc);

        // Estado inválido
        await Assert.ThrowsAsync<BadRequestException>(() =>
            service.ChangeStatusAsync(1, 1, new CambiarEstadoAnimalRequest
            {
                EstadoNuevo = "estado_inventado",
                Descripcion = "Cambio inválido"
            }));

        // Cambio al mismo estado actual
        await Assert.ThrowsAsync<ConflictException>(() =>
            service.ChangeStatusAsync(1, 1, new CambiarEstadoAnimalRequest
            {
                EstadoNuevo = "en_rehabilitacion",
                Descripcion = "Mismo estado"
            }));

        // Animal anulado
        await Assert.ThrowsAsync<ConflictException>(() =>
            service.ChangeStatusAsync(1, 2, new CambiarEstadoAnimalRequest
            {
                EstadoNuevo = "liberado",
                Descripcion = "No permitido"
            }));
    }

    [Fact]
    public async Task ChangeStatusAsync_WhenTransactionFails_ShouldRollbackStatusAndNotPersistHistory()
    {
        var store = new InMemoryAnimalsStore { ThrowOnStatusChangeTransaction = true };
        store.SeedAnimal(new Animal
        {
            Id = 1,
            OrganizationId = 1,
            Sex = "hembra",
            AdmissionDate = new DateOnly(2026, 12, 1),
            GeneralStatus = "bajo_gestion",
            IsVoided = false
        });

        var service = CreateService(store);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.ChangeStatusAsync(1, 1, new CambiarEstadoAnimalRequest
            {
                EstadoNuevo = "liberado",
                Descripcion = "Intento con fallo de BD"
            }));

        Assert.Equal("bajo_gestion", store.Animals[0].GeneralStatus);
        Assert.Empty(store.Histories);
    }
}
