using Rastro.API.Modules.Animals.DTOs;
using Rastro.API.Modules.Animals.Entities;
using Rastro.API.Shared.Exceptions;
using Rastro.API.Shared.Interfaces;
using Rastro.API.Shared.Responses;

namespace Rastro.API.Modules.Animals.Services;

public sealed class AnimalsService(
    IAnimalsStore store,
    ICurrentUserService currentUser,
    IDateTimeProvider dateTimeProvider) : IAnimalsService
{
    private const string InitialStatus = "bajo_gestion";

    public async Task<PagedResult<AnimalDto>> ListAsync(
        int organizationId,
        AnimalListQuery query,
        PaginationQuery paging,
        CancellationToken cancellationToken = default)
    {
        await EnsureOrganizationExistsAsync(organizationId, cancellationToken);

        string? parsedStatus = null;
        if (!string.IsNullOrWhiteSpace(query.EstadoGeneral))
        {
            parsedStatus = AnimalCatalog.ParseStatus(query.EstadoGeneral);
        }

        var (items, total) = await store.ListAsync(
            organizationId,
            query.Search,
            query.IdEspecie,
            parsedStatus,
            query.IncluirAnulados,
            paging.Skip,
            paging.NormalizedPageSize,
            cancellationToken);

        var dtos = items.Select(ToDto).ToList();
        return PagedResult<AnimalDto>.Create(dtos, total, paging.NormalizedPage, paging.NormalizedPageSize);
    }

    public async Task<AnimalDto> GetByIdAsync(
        int organizationId,
        int animalId,
        CancellationToken cancellationToken = default)
    {
        await EnsureOrganizationExistsAsync(organizationId, cancellationToken);

        var record = await store.FindByIdAsync(organizationId, animalId, cancellationToken)
            ?? throw new NotFoundException("El animal no existe en esta organización.");

        return ToDto(record);
    }

    public async Task<AnimalDto> CreateAsync(
        int organizationId,
        AnimalRequest request,
        CancellationToken cancellationToken = default)
    {
        await EnsureOrganizationExistsAsync(organizationId, cancellationToken);
        var userId = currentUser.UserId ?? throw new UnauthorizedException();

        var species = await ValidateSpeciesAsync(request.IdEspecie, requireActive: true, cancellationToken);
        var internalCode = NormalizeOptional(request.CodigoInterno);
        if (internalCode is not null &&
            await store.ExistsInternalCodeAsync(organizationId, internalCode, excludeAnimalId: null, cancellationToken))
        {
            throw new ConflictException($"Ya existe un animal con el código interno '{internalCode}' en esta organización.");
        }

        var sex = AnimalCatalog.ParseSex(request.Sexo);
        var admissionDate = ValidateAdmissionDate(request.FechaIngreso);
        var now = dateTimeProvider.UtcNow;

        var animal = new Animal
        {
            OrganizationId = organizationId,
            SpeciesId = species?.Id,
            InternalCode = internalCode,
            Name = NormalizeOptional(request.Nombre),
            Sex = sex,
            ApproximateAge = NormalizeOptional(request.EdadAproximada),
            AdmissionDate = admissionDate,
            AdmissionOrigin = NormalizeOptional(request.OrigenIngreso),
            RescueDescription = NormalizeOptional(request.DescripcionRescate),
            GeneralStatus = InitialStatus,
            IsVoided = false,
            CreatedAtUtc = now
        };

        var initialHistory = new AnimalHistory
        {
            EventType = AnimalCatalog.StatusChange,
            PreviousStatus = null,
            NewStatus = InitialStatus,
            Description = "Registro inicial del animal en la organización.",
            EventDateUtc = now,
            ChangedByUserId = userId,
            CreatedAtUtc = now
        };

        await store.CreateWithInitialHistoryAsync(animal, initialHistory, cancellationToken);

        return ToDto(new AnimalRecord(animal, null, species?.CommonName, species?.ScientificName));
    }

    public async Task<AnimalDto> UpdateAsync(
        int organizationId,
        int animalId,
        AnimalRequest request,
        CancellationToken cancellationToken = default)
    {
        await EnsureOrganizationExistsAsync(organizationId, cancellationToken);

        var record = await store.FindByIdAsync(organizationId, animalId, cancellationToken)
            ?? throw new NotFoundException("El animal no existe en esta organización.");

        var animal = record.Animal;
        if (animal.IsVoided)
        {
            throw new ConflictException("No se puede editar un animal que fue anulado.");
        }

        var requireActiveSpecies = request.IdEspecie.HasValue && request.IdEspecie != animal.SpeciesId;
        var species = await ValidateSpeciesAsync(request.IdEspecie, requireActiveSpecies, cancellationToken);

        var internalCode = NormalizeOptional(request.CodigoInterno);
        if (internalCode is not null &&
            await store.ExistsInternalCodeAsync(organizationId, internalCode, excludeAnimalId: animal.Id, cancellationToken))
        {
            throw new ConflictException($"Ya existe un animal con el código interno '{internalCode}' en esta organización.");
        }

        var sex = AnimalCatalog.ParseSex(request.Sexo);
        var admissionDate = ValidateAdmissionDate(request.FechaIngreso);

        animal.SpeciesId = species?.Id;
        animal.InternalCode = internalCode;
        animal.Name = NormalizeOptional(request.Nombre);
        animal.Sex = sex;
        animal.ApproximateAge = NormalizeOptional(request.EdadAproximada);
        animal.AdmissionDate = admissionDate;
        animal.AdmissionOrigin = NormalizeOptional(request.OrigenIngreso);
        animal.RescueDescription = NormalizeOptional(request.DescripcionRescate);
        animal.UpdatedAtUtc = dateTimeProvider.UtcNow;

        await store.SaveChangesAsync(cancellationToken);

        return ToDto(new AnimalRecord(animal, record.VoidedByUserName, species?.CommonName, species?.ScientificName));
    }

    public async Task<AnimalDto> VoidAsync(
        int organizationId,
        int animalId,
        AnularAnimalRequest request,
        CancellationToken cancellationToken = default)
    {
        await EnsureOrganizationExistsAsync(organizationId, cancellationToken);
        var userId = currentUser.UserId ?? throw new UnauthorizedException();

        var reason = request.Motivo.Trim();
        if (reason.Length < 5 || reason.Length > 500)
        {
            throw new BadRequestException("El motivo de anulación debe tener entre 5 y 500 caracteres.");
        }

        var record = await store.FindByIdAsync(organizationId, animalId, cancellationToken)
            ?? throw new NotFoundException("El animal no existe en esta organización.");

        var animal = record.Animal;
        if (animal.IsVoided)
        {
            throw new ConflictException("El animal ya se encuentra anulado.");
        }

        var now = dateTimeProvider.UtcNow;
        animal.IsVoided = true;
        animal.VoidReason = reason;
        animal.VoidedAtUtc = now;
        animal.VoidedByUserId = userId;
        animal.UpdatedAtUtc = now;

        await store.SaveChangesAsync(cancellationToken);

        var userName = await store.FindUserFullNameAsync(userId, cancellationToken);
        return ToDto(new AnimalRecord(
            animal,
            userName,
            record.SpeciesCommonName,
            record.SpeciesScientificName));
    }

    public async Task<IReadOnlyList<HistorialAnimalDto>> ListHistoryAsync(
        int organizationId,
        int animalId,
        CancellationToken cancellationToken = default)
    {
        await EnsureOrganizationExistsAsync(organizationId, cancellationToken);

        _ = await store.FindByIdAsync(organizationId, animalId, cancellationToken)
            ?? throw new NotFoundException("El animal no existe en esta organización.");

        var rows = await store.ListHistoryAsync(organizationId, animalId, cancellationToken);
        return rows.Select(ToHistoryDto).ToList();
    }

    public async Task<HistorialAnimalDto> AddGeneralEventAsync(
        int organizationId,
        int animalId,
        EventoGeneralRequest request,
        CancellationToken cancellationToken = default)
    {
        await EnsureOrganizationExistsAsync(organizationId, cancellationToken);
        var userId = currentUser.UserId ?? throw new UnauthorizedException();
        var description = ValidateHistoryDescription(request.Descripcion);

        var record = await store.FindByIdAsync(organizationId, animalId, cancellationToken)
            ?? throw new NotFoundException("El animal no existe en esta organización.");

        if (record.Animal.IsVoided)
        {
            throw new ConflictException("No se pueden registrar eventos en un animal que fue anulado.");
        }

        var now = dateTimeProvider.UtcNow;
        var history = new AnimalHistory
        {
            AnimalId = record.Animal.Id,
            EventType = AnimalCatalog.GeneralEvent,
            PreviousStatus = null,
            NewStatus = null,
            Description = description,
            EventDateUtc = now,
            ChangedByUserId = userId,
            CreatedAtUtc = now
        };

        await store.AddHistoryEventAsync(history, cancellationToken);

        var userName = await store.FindUserFullNameAsync(userId, cancellationToken);
        return ToHistoryDto(new AnimalHistoryRecord(history, userName));
    }

    public async Task<AnimalDto> ChangeStatusAsync(
        int organizationId,
        int animalId,
        CambiarEstadoAnimalRequest request,
        CancellationToken cancellationToken = default)
    {
        await EnsureOrganizationExistsAsync(organizationId, cancellationToken);
        var userId = currentUser.UserId ?? throw new UnauthorizedException();
        var newStatus = AnimalCatalog.ParseStatus(request.EstadoNuevo);
        var description = ValidateHistoryDescription(request.Descripcion);

        var record = await store.FindByIdAsync(organizationId, animalId, cancellationToken)
            ?? throw new NotFoundException("El animal no existe en esta organización.");

        var animal = record.Animal;
        if (animal.IsVoided)
        {
            throw new ConflictException("No se puede cambiar el estado de un animal que fue anulado.");
        }

        if (string.Equals(animal.GeneralStatus, newStatus, StringComparison.Ordinal))
        {
            throw new ConflictException($"El animal ya se encuentra en estado '{AnimalCatalog.StatusLabel(newStatus)}'.");
        }

        var previousStatus = animal.GeneralStatus;
        var now = dateTimeProvider.UtcNow;

        animal.GeneralStatus = newStatus;
        animal.UpdatedAtUtc = now;

        var history = new AnimalHistory
        {
            AnimalId = animal.Id,
            EventType = AnimalCatalog.StatusChange,
            PreviousStatus = previousStatus,
            NewStatus = newStatus,
            Description = description,
            EventDateUtc = now,
            ChangedByUserId = userId,
            CreatedAtUtc = now
        };

        await store.ChangeStatusWithHistoryAsync(animal, history, cancellationToken);

        return ToDto(new AnimalRecord(
            animal,
            record.VoidedByUserName,
            record.SpeciesCommonName,
            record.SpeciesScientificName));
    }

    private static string ValidateHistoryDescription(string? rawDescription)
    {
        var description = rawDescription?.Trim() ?? string.Empty;
        if (description.Length < 3 || description.Length > 1000)
        {
            throw new BadRequestException("La descripción debe tener entre 3 y 1000 caracteres.");
        }

        return description;
    }

    private async Task EnsureOrganizationExistsAsync(int organizationId, CancellationToken cancellationToken)
    {
        if (!await store.OrganizationExistsAsync(organizationId, cancellationToken))
        {
            throw new NotFoundException("La organización no existe o está inactiva.");
        }
    }

    private async Task<Species?> ValidateSpeciesAsync(
        int? speciesId,
        bool requireActive,
        CancellationToken cancellationToken)
    {
        if (!speciesId.HasValue)
        {
            return null;
        }

        var species = await store.FindSpeciesByIdAsync(speciesId.Value, cancellationToken)
            ?? throw new NotFoundException("La especie seleccionada no existe.");

        if (requireActive && !species.IsActive)
        {
            throw new BadRequestException("La especie seleccionada está inactiva.");
        }

        return species;
    }

    private DateOnly ValidateAdmissionDate(DateOnly? fechaIngreso)
    {
        if (!fechaIngreso.HasValue)
        {
            throw new BadRequestException("La fecha de ingreso es obligatoria.");
        }

        var maxAllowed = DateOnly.FromDateTime(dateTimeProvider.UtcNow);
        if (fechaIngreso.Value > maxAllowed)
        {
            throw new BadRequestException("La fecha de ingreso no puede ser futura.");
        }

        return fechaIngreso.Value;
    }

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static AnimalDto ToDto(AnimalRecord record)
    {
        var a = record.Animal;
        return new AnimalDto(
            a.Id,
            a.OrganizationId,
            a.SpeciesId,
            record.SpeciesCommonName,
            record.SpeciesScientificName,
            a.InternalCode,
            a.Name,
            a.Sex,
            a.ApproximateAge,
            a.AdmissionDate,
            a.AdmissionOrigin,
            a.RescueDescription,
            a.GeneralStatus,
            a.IsVoided,
            a.VoidReason,
            a.VoidedAtUtc,
            a.VoidedByUserId,
            record.VoidedByUserName,
            a.CreatedAtUtc,
            a.UpdatedAtUtc);
    }

    private static HistorialAnimalDto ToHistoryDto(AnimalHistoryRecord record)
    {
        var h = record.History;
        return new HistorialAnimalDto(
            h.Id,
            h.AnimalId,
            h.EventType,
            h.PreviousStatus,
            h.NewStatus,
            h.Description,
            h.EventDateUtc,
            h.ChangedByUserId,
            record.ChangedByUserName,
            h.CreatedAtUtc);
    }
}
