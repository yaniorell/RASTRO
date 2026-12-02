using Microsoft.EntityFrameworkCore;
using Rastro.API.Infrastructure.Identity;
using Rastro.API.Infrastructure.Persistence;
using Rastro.API.Modules.Organizations.DTOs;
using Rastro.API.Modules.Organizations.Entities;
using Rastro.API.Shared.Exceptions;
using Rastro.API.Shared.Interfaces;

namespace Rastro.API.Modules.Organizations.Services;

public sealed class PublicationsService(AppDbContext db, ICurrentUserService currentUser) : IPublicationsService
{
    public async Task<IReadOnlyList<PublicacionDto>> ListAsync(int organizationId, CancellationToken ct)
    {
        await EnsureOrganizationExistsAsync(organizationId, ct);

        // Vista de gestion: incluye borradores. Primero los borradores, luego lo mas reciente.
        var rows = await db.Set<Publication>().AsNoTracking()
            .Where(p => p.OrganizationId == organizationId)
            .OrderBy(p => p.Status == "draft" ? 0 : 1)
            .ThenByDescending(p => p.PublishedAtUtc ?? p.CreatedAtUtc)
            .ThenByDescending(p => p.Id)
            .ToListAsync(ct);

        return rows.Select(ToDto).ToList();
    }

    public async Task<PublicacionDto> CreateAsync(int organizationId, PublicacionRequest request, CancellationToken ct)
    {
        await EnsureOrganizationExistsAsync(organizationId, ct);

        // El autor sale del token, nunca del cuerpo de la peticion.
        var authorId = currentUser.UserId ?? throw new UnauthorizedException();

        var publication = new Publication
        {
            OrganizationId = organizationId,
            AuthorUserId = authorId,
            Title = request.Titulo.Trim(),
            Content = request.Contenido.Trim(),
            Type = request.Tipo.Trim(),
            ImageUrl = NormalizeOptional(request.Imagen),
            CreatedAtUtc = DateTime.UtcNow
        };
        ApplyStatus(publication, request.Estado is null ? "draft" : ParseStatus(request.Estado));

        db.Set<Publication>().Add(publication);
        await db.SaveChangesAsync(ct);
        return ToDto(publication);
    }

    public async Task<PublicacionDto> UpdateAsync(int organizationId, int publicationId, PublicacionRequest request, CancellationToken ct)
    {
        var publication = await FindAsync(organizationId, publicationId, ct);

        publication.Title = request.Titulo.Trim();
        publication.Content = request.Contenido.Trim();
        publication.Type = request.Tipo.Trim();
        publication.ImageUrl = NormalizeOptional(request.Imagen);
        if (request.Estado is not null)
        {
            ApplyStatus(publication, ParseStatus(request.Estado));
        }
        publication.UpdatedAtUtc = DateTime.UtcNow;

        await db.SaveChangesAsync(ct);
        return ToDto(publication);
    }

    public async Task DeleteAsync(int organizationId, int publicationId, CancellationToken ct)
    {
        var publication = await FindAsync(organizationId, publicationId, ct);
        db.Set<Publication>().Remove(publication);
        await db.SaveChangesAsync(ct);
    }

    // Al pasar a "published" se guarda la fecha (si ya estaba publicada se conserva la original).
    // Un borrador no tiene fecha de publicacion.
    private static void ApplyStatus(Publication publication, string status)
    {
        publication.Status = status;
        publication.PublishedAtUtc = status == "published"
            ? publication.PublishedAtUtc ?? DateTime.UtcNow
            : null;
    }

    // Busca la publicacion DENTRO de la organizacion: asi nadie edita la de otra organizacion.
    private async Task<Publication> FindAsync(int organizationId, int publicationId, CancellationToken ct) =>
        await db.Set<Publication>().FirstOrDefaultAsync(p => p.Id == publicationId && p.OrganizationId == organizationId, ct)
        ?? throw new NotFoundException("La publicacion no existe en esta organizacion.");

    private async Task EnsureOrganizationExistsAsync(int organizationId, CancellationToken ct)
    {
        var exists = await db.Set<Organization>().AnyAsync(o => o.Id == organizationId, ct);
        if (!exists)
        {
            throw new NotFoundException("La organizacion no existe.");
        }
    }

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static string ParseStatus(string value) =>
        ContractValues.PublicationStatus.ToDatabase(value)
        ?? throw new BadRequestException("Estado invalido. Use borrador o publicada.");

    private static PublicacionDto ToDto(Publication p) =>
        new(p.Id, p.OrganizationId, p.AuthorUserId, p.Title, p.Content, p.Type, p.ImageUrl,
            p.PublishedAtUtc, ContractValues.PublicationStatus.ToContract(p.Status));
}
