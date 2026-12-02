using Microsoft.EntityFrameworkCore;
using Rastro.API.Infrastructure.Identity;
using Rastro.API.Infrastructure.Persistence;
using Rastro.API.Modules.Organizations.DTOs;
using Rastro.API.Modules.Organizations.Entities;
using Rastro.API.Shared.Exceptions;

namespace Rastro.API.Modules.Organizations.Services;

public sealed class NeedsService(AppDbContext db) : INeedsService
{
    public async Task<IReadOnlyList<NecesidadDto>> ListAsync(int organizationId, CancellationToken ct)
    {
        await EnsureOrganizationExistsAsync(organizationId, ct);

        // Vista de gestion: incluye las cubiertas. Primero las abiertas, luego por prioridad.
        var rows = await db.Set<Need>().AsNoTracking()
            .Where(n => n.OrganizationId == organizationId)
            .OrderBy(n => n.Status == "open" ? 0 : 1)
            .ThenBy(n => n.Priority == "high" ? 0 : n.Priority == "medium" ? 1 : 2)
            .ThenBy(n => n.Id)
            .ToListAsync(ct);

        return rows.Select(ToDto).ToList();
    }

    public async Task<NecesidadDto> CreateAsync(int organizationId, NecesidadRequest request, CancellationToken ct)
    {
        await EnsureOrganizationExistsAsync(organizationId, ct);

        var need = new Need
        {
            OrganizationId = organizationId,
            Description = request.Descripcion.Trim(),
            Priority = ParsePriority(request.Prioridad),
            Status = "open",
            CreatedAtUtc = DateTime.UtcNow
        };

        db.Set<Need>().Add(need);
        await db.SaveChangesAsync(ct);
        return ToDto(need);
    }

    public async Task<NecesidadDto> UpdateAsync(int organizationId, int needId, NecesidadRequest request, CancellationToken ct)
    {
        var need = await FindAsync(organizationId, needId, ct);

        need.Description = request.Descripcion.Trim();
        need.Priority = ParsePriority(request.Prioridad);
        if (request.Estado is not null)
        {
            need.Status = ParseStatus(request.Estado);
        }
        need.UpdatedAtUtc = DateTime.UtcNow;

        await db.SaveChangesAsync(ct);
        return ToDto(need);
    }

    public async Task DeleteAsync(int organizationId, int needId, CancellationToken ct)
    {
        var need = await FindAsync(organizationId, needId, ct);
        db.Set<Need>().Remove(need);
        await db.SaveChangesAsync(ct);
    }

    // Busca la necesidad DENTRO de la organizacion: asi nadie edita la de otra organizacion.
    private async Task<Need> FindAsync(int organizationId, int needId, CancellationToken ct) =>
        await db.Set<Need>().FirstOrDefaultAsync(n => n.Id == needId && n.OrganizationId == organizationId, ct)
        ?? throw new NotFoundException("La necesidad no existe en esta organizacion.");

    private async Task EnsureOrganizationExistsAsync(int organizationId, CancellationToken ct)
    {
        var exists = await db.Set<Organization>().AnyAsync(o => o.Id == organizationId, ct);
        if (!exists)
        {
            throw new NotFoundException("La organizacion no existe.");
        }
    }

    private static string ParsePriority(string value) =>
        ContractValues.NeedPriority.ToDatabase(value)
        ?? throw new BadRequestException("Prioridad invalida. Use alta, media o baja.");

    private static string ParseStatus(string value) =>
        ContractValues.NeedStatus.ToDatabase(value)
        ?? throw new BadRequestException("Estado de necesidad invalido.");

    private static NecesidadDto ToDto(Need n) =>
        new(n.Id, n.OrganizationId, n.Description,
            ContractValues.NeedPriority.ToContract(n.Priority),
            ContractValues.NeedStatus.ToContract(n.Status));
}

