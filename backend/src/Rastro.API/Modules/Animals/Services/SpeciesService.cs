using Rastro.API.Modules.Animals.DTOs;
using Rastro.API.Modules.Animals.Entities;
using Rastro.API.Shared.Constants;
using Rastro.API.Shared.Exceptions;
using Rastro.API.Shared.Interfaces;
using Rastro.API.Shared.Responses;

namespace Rastro.API.Modules.Animals.Services;

public sealed class SpeciesService(
    ISpeciesStore store,
    ICurrentUserService currentUser,
    IDateTimeProvider dateTimeProvider) : ISpeciesService
{
    public async Task<PagedResult<EspecieDto>> ListAsync(
        string? search,
        bool? activo,
        PaginationQuery paging,
        CancellationToken cancellationToken = default)
    {
        var isPlatformAdmin = currentUser.IsInGlobalRole(Roles.PlatformAdmin);

        if (!isPlatformAdmin && activo == false)
        {
            throw new ForbiddenException("Solo el administrador de plataforma puede consultar especies inactivas.");
        }

        // Los usuarios normales ven únicamente especies activas por defecto.
        bool? effectiveIsActive = isPlatformAdmin ? activo : true;

        var (items, total) = await store.ListAsync(
            search,
            effectiveIsActive,
            paging.Skip,
            paging.NormalizedPageSize,
            cancellationToken);

        var dtos = items.Select(ToDto).ToList();
        return PagedResult<EspecieDto>.Create(dtos, total, paging.NormalizedPage, paging.NormalizedPageSize);
    }

    public async Task<EspecieDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var species = await store.FindByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("La especie no existe.");

        return ToDto(species);
    }

    public async Task<EspecieDto> CreateAsync(EspecieRequest request, CancellationToken cancellationToken = default)
    {
        var (commonName, scientificName) = ValidateAndNormalizeNames(request);
        await EnsureNoDuplicatesAsync(commonName, scientificName, excludeId: null, cancellationToken);

        var species = new Species
        {
            CommonName = commonName,
            ScientificName = scientificName,
            IsActive = true,
            CreatedAtUtc = dateTimeProvider.UtcNow
        };

        await store.AddAsync(species, cancellationToken);
        await store.SaveChangesAsync(cancellationToken);

        return ToDto(species);
    }

    public async Task<EspecieDto> UpdateAsync(int id, EspecieRequest request, CancellationToken cancellationToken = default)
    {
        var species = await store.FindByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("La especie no existe.");

        var (commonName, scientificName) = ValidateAndNormalizeNames(request);
        await EnsureNoDuplicatesAsync(commonName, scientificName, excludeId: id, cancellationToken);

        species.CommonName = commonName;
        species.ScientificName = scientificName;
        species.UpdatedAtUtc = dateTimeProvider.UtcNow;

        await store.SaveChangesAsync(cancellationToken);

        return ToDto(species);
    }

    public async Task<EspecieDto> SetActiveAsync(
        int id,
        EspecieActivaRequest request,
        CancellationToken cancellationToken = default)
    {
        if (!request.Activo.HasValue)
        {
            throw new BadRequestException("El estado activo es obligatorio.");
        }

        var species = await store.FindByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("La especie no existe.");

        if (species.IsActive != request.Activo.Value)
        {
            species.IsActive = request.Activo.Value;
            species.UpdatedAtUtc = dateTimeProvider.UtcNow;
            await store.SaveChangesAsync(cancellationToken);
        }

        return ToDto(species);
    }

    private static (string CommonName, string? ScientificName) ValidateAndNormalizeNames(EspecieRequest request)
    {
        var commonName = request.NombreComun.Trim();
        if (commonName.Length < 2 || commonName.Length > 150)
        {
            throw new BadRequestException("El nombre común debe tener entre 2 y 150 caracteres.");
        }

        var scientificName = string.IsNullOrWhiteSpace(request.NombreCientifico)
            ? null
            : request.NombreCientifico.Trim();

        if (scientificName is { Length: > 200 })
        {
            throw new BadRequestException("El nombre científico no puede superar los 200 caracteres.");
        }

        return (commonName, scientificName);
    }

    private async Task EnsureNoDuplicatesAsync(
        string commonName,
        string? scientificName,
        int? excludeId,
        CancellationToken cancellationToken)
    {
        if (await store.ExistsCommonNameAsync(commonName, excludeId, cancellationToken))
        {
            throw new ConflictException($"Ya existe una especie registrada con el nombre común '{commonName}'.");
        }

        if (scientificName is not null &&
            await store.ExistsScientificNameAsync(scientificName, excludeId, cancellationToken))
        {
            throw new ConflictException($"Ya existe una especie registrada con el nombre científico '{scientificName}'.");
        }
    }

    private static EspecieDto ToDto(Species s) =>
        new(s.Id, s.CommonName, s.ScientificName, s.IsActive, s.CreatedAtUtc, s.UpdatedAtUtc);
}
