using Microsoft.EntityFrameworkCore;
using Rastro.API.Infrastructure.Identity;
using Rastro.API.Infrastructure.Persistence;
using Rastro.API.Modules.Organizations.DTOs;
using Rastro.API.Modules.Organizations.Entities;
using Rastro.API.Shared.Exceptions;

namespace Rastro.API.Modules.Organizations.Services;

public sealed class DonationChannelsService(AppDbContext db) : IDonationChannelsService
{
    public async Task<IReadOnlyList<CanalDonacionDto>> ListAsync(int organizationId, CancellationToken ct)
    {
        await EnsureOrganizationExistsAsync(organizationId, ct);

        // Vista de gestion: incluye los inactivos. Primero los activos.
        var rows = await db.Set<DonationChannel>().AsNoTracking()
            .Where(d => d.OrganizationId == organizationId)
            .OrderByDescending(d => d.IsActive)
            .ThenBy(d => d.Id)
            .ToListAsync(ct);

        return rows.Select(ToDto).ToList();
    }

    public async Task<CanalDonacionDto> CreateAsync(int organizationId, CanalDonacionRequest request, CancellationToken ct)
    {
        await EnsureOrganizationExistsAsync(organizationId, ct);

        var channel = new DonationChannel
        {
            OrganizationId = organizationId,
            Type = ParseType(request.Tipo),
            Detail = request.Detalle.Trim(),
            IsActive = request.Activo ?? true,
            CreatedAtUtc = DateTime.UtcNow
        };

        db.Set<DonationChannel>().Add(channel);
        await db.SaveChangesAsync(ct);
        return ToDto(channel);
    }

    public async Task<CanalDonacionDto> UpdateAsync(int organizationId, int channelId, CanalDonacionRequest request, CancellationToken ct)
    {
        var channel = await FindAsync(organizationId, channelId, ct);

        channel.Type = ParseType(request.Tipo);
        channel.Detail = request.Detalle.Trim();
        if (request.Activo is { } active)
        {
            channel.IsActive = active;
        }
        channel.UpdatedAtUtc = DateTime.UtcNow;

        await db.SaveChangesAsync(ct);
        return ToDto(channel);
    }

    public async Task DeleteAsync(int organizationId, int channelId, CancellationToken ct)
    {
        var channel = await FindAsync(organizationId, channelId, ct);
        db.Set<DonationChannel>().Remove(channel);
        await db.SaveChangesAsync(ct);
    }

    // Busca el canal DENTRO de la organizacion: asi nadie edita el de otra organizacion.
    private async Task<DonationChannel> FindAsync(int organizationId, int channelId, CancellationToken ct) =>
        await db.Set<DonationChannel>().FirstOrDefaultAsync(d => d.Id == channelId && d.OrganizationId == organizationId, ct)
        ?? throw new NotFoundException("El canal de donacion no existe en esta organizacion.");

    private async Task EnsureOrganizationExistsAsync(int organizationId, CancellationToken ct)
    {
        var exists = await db.Set<Organization>().AnyAsync(o => o.Id == organizationId, ct);
        if (!exists)
        {
            throw new NotFoundException("La organizacion no existe.");
        }
    }

    private static string ParseType(string value) =>
        ContractValues.DonationChannelType.ToDatabase(value)
        ?? throw new BadRequestException("Tipo de canal invalido. Use cuenta, enlace o qr.");

    private static CanalDonacionDto ToDto(DonationChannel d) =>
        new(d.Id, d.OrganizationId, ContractValues.DonationChannelType.ToContract(d.Type), d.Detail, d.IsActive);
}
