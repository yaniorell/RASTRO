using Microsoft.EntityFrameworkCore;
using Rastro.API.Infrastructure.Identity;
using Rastro.API.Infrastructure.Persistence;
using Rastro.API.Modules.Citizens.DTOs;
using Rastro.API.Modules.Citizens.Entities;
using Rastro.API.Shared.Exceptions;
using Rastro.API.Shared.Interfaces;

namespace Rastro.API.Modules.Citizens.Services;

public sealed class CitizenProfileService(
    AppDbContext db,
    IDateTimeProvider dateTimeProvider) : ICitizenProfileService
{
    public async Task<PerfilCiudadanoDto> GetOwnProfileAsync(
        int userId,
        CancellationToken cancellationToken = default)
    {
        var user = await db.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == userId && u.IsActive, cancellationToken)
            ?? throw new UnauthorizedException("Usuario no encontrado o inactivo.");

        var profile = await db.Set<CitizenProfile>()
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.UserId == userId, cancellationToken);

        return MapDto(user, profile);
    }

    public async Task<PerfilCiudadanoDto> UpsertOwnProfileAsync(
        int userId,
        ActualizarPerfilCiudadanoRequest request,
        CancellationToken cancellationToken = default)
    {
        var user = await db.Users
            .FirstOrDefaultAsync(u => u.Id == userId && u.IsActive, cancellationToken)
            ?? throw new UnauthorizedException("Usuario no encontrado o inactivo.");

        var now = dateTimeProvider.UtcNow;
        user.FullName = request.Nombre.Trim();
        user.UpdatedAtUtc = now;

        var profile = await db.Set<CitizenProfile>()
            .FirstOrDefaultAsync(p => p.UserId == userId, cancellationToken);

        if (profile is null)
        {
            profile = new CitizenProfile
            {
                UserId = userId,
                CreatedAtUtc = now
            };
            db.Set<CitizenProfile>().Add(profile);
        }

        profile.ContactPhone = NormalizeOptional(request.Telefono);
        profile.Department = NormalizeOptional(request.Departamento);
        profile.Municipality = NormalizeOptional(request.Municipio);
        profile.ReferenceZone = NormalizeOptional(request.ZonaReferencia);
        profile.SkillsSummary = NormalizeOptional(request.Habilidades);
        profile.Availability = NormalizeOptional(request.Disponibilidad);

        if (request.AceptaPoliticaPrivacidad && !profile.AcceptsPrivacyPolicy)
        {
            profile.AcceptsPrivacyPolicy = true;
            profile.PolicyAcceptedAtUtc = now;
        }
        else if (!request.AceptaPoliticaPrivacidad)
        {
            profile.AcceptsPrivacyPolicy = false;
            profile.PolicyAcceptedAtUtc = null;
        }

        profile.UpdatedAtUtc = now;

        await db.SaveChangesAsync(cancellationToken);
        return MapDto(user, profile);
    }

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static PerfilCiudadanoDto MapDto(ApplicationUser user, CitizenProfile? profile)
    {
        var complete = profile is not null
            && !string.IsNullOrWhiteSpace(profile.Department)
            && !string.IsNullOrWhiteSpace(profile.Municipality)
            && profile.AcceptsPrivacyPolicy;

        return new PerfilCiudadanoDto(
            IdUsuario: user.Id,
            Nombre: user.FullName,
            Correo: user.Email ?? string.Empty,
            FotoUrl: user.PhotoUrl,
            Telefono: profile?.ContactPhone,
            Departamento: profile?.Department,
            Municipio: profile?.Municipality,
            ZonaReferencia: profile?.ReferenceZone,
            Habilidades: profile?.SkillsSummary,
            Disponibilidad: profile?.Availability,
            AceptaPoliticaPrivacidad: profile?.AcceptsPrivacyPolicy ?? false,
            PerfilCompleto: complete,
            FechaActualizacionUtc: profile?.UpdatedAtUtc ?? user.UpdatedAtUtc);
    }
}
