using Microsoft.EntityFrameworkCore;
using Rastro.API.Infrastructure.Identity;
using Rastro.API.Infrastructure.Persistence;
using Rastro.API.Modules.Organizations.DTOs;
using Rastro.API.Modules.Organizations.Entities;
using Rastro.API.Shared.Exceptions;

namespace Rastro.API.Modules.Organizations.Services;

public sealed class CampaignsService(AppDbContext db) : ICampaignsService
{
    public async Task<IReadOnlyList<CampanaDto>> ListAsync(int organizationId, CancellationToken ct)
    {
        await EnsureOrganizationExistsAsync(organizationId, ct);

        // Vista de gestion: incluye borradores y finalizadas. Primero las activas, luego por fecha de inicio.
        var rows = await db.Set<Campaign>().AsNoTracking()
            .Where(c => c.OrganizationId == organizationId)
            .OrderBy(c => c.Status == "active" ? 0 : c.Status == "draft" ? 1 : 2)
            .ThenByDescending(c => c.StartDate)
            .ThenBy(c => c.Id)
            .ToListAsync(ct);

        return rows.Select(ToDto).ToList();
    }

    public async Task<CampanaDto> CreateAsync(int organizationId, CampanaRequest request, CancellationToken ct)
    {
        await EnsureOrganizationExistsAsync(organizationId, ct);
        var (start, end) = ValidateDates(request);

        var campaign = new Campaign
        {
            OrganizationId = organizationId,
            Title = request.Titulo.Trim(),
            Description = request.Descripcion.Trim(),
            Type = ParseType(request.Tipo),
            StartDate = start,
            EndDate = end,
            Status = request.Estado is null ? "draft" : ParseStatus(request.Estado),
            CreatedAtUtc = DateTime.UtcNow
        };

        db.Set<Campaign>().Add(campaign);
        await db.SaveChangesAsync(ct);
        return ToDto(campaign);
    }

    public async Task<CampanaDto> UpdateAsync(int organizationId, int campaignId, CampanaRequest request, CancellationToken ct)
    {
        var campaign = await FindAsync(organizationId, campaignId, ct);
        var (start, end) = ValidateDates(request);

        campaign.Title = request.Titulo.Trim();
        campaign.Description = request.Descripcion.Trim();
        campaign.Type = ParseType(request.Tipo);
        campaign.StartDate = start;
        campaign.EndDate = end;
        if (request.Estado is not null)
        {
            campaign.Status = ParseStatus(request.Estado);
        }
        campaign.UpdatedAtUtc = DateTime.UtcNow;

        await db.SaveChangesAsync(ct);
        return ToDto(campaign);
    }

    public async Task DeleteAsync(int organizationId, int campaignId, CancellationToken ct)
    {
        var campaign = await FindAsync(organizationId, campaignId, ct);
        db.Set<Campaign>().Remove(campaign);
        await db.SaveChangesAsync(ct);
    }

    // Misma regla que el CHECK CK_Campaigns_Dates: se valida antes para responder 400 y no un error de SQL.
    private static (DateOnly Start, DateOnly? End) ValidateDates(CampanaRequest request)
    {
        var start = request.FechaInicio
            ?? throw new BadRequestException("La fecha de inicio es obligatoria.");

        if (request.FechaFin is { } end && end < start)
        {
            throw new BadRequestException("La fecha de fin no puede ser anterior a la fecha de inicio.");
        }

        return (start, request.FechaFin);
    }

    // Busca la campana DENTRO de la organizacion: asi nadie edita la de otra organizacion.
    private async Task<Campaign> FindAsync(int organizationId, int campaignId, CancellationToken ct) =>
        await db.Set<Campaign>().FirstOrDefaultAsync(c => c.Id == campaignId && c.OrganizationId == organizationId, ct)
        ?? throw new NotFoundException("La campana no existe en esta organizacion.");

    private async Task EnsureOrganizationExistsAsync(int organizationId, CancellationToken ct)
    {
        var exists = await db.Set<Organization>().AnyAsync(o => o.Id == organizationId, ct);
        if (!exists)
        {
            throw new NotFoundException("La organizacion no existe.");
        }
    }

    private static string ParseType(string value) =>
        ContractValues.CampaignType.ToDatabase(value)
        ?? throw new BadRequestException("Tipo de campana invalido. Use concientizacion o recoleccion.");

    private static string ParseStatus(string value) =>
        ContractValues.CampaignStatus.ToDatabase(value)
        ?? throw new BadRequestException("Estado de campana invalido. Use borrador, activa o finalizada.");

    private static CampanaDto ToDto(Campaign c) =>
        new(c.Id, c.OrganizationId, c.Title, c.Description,
            ContractValues.CampaignType.ToContract(c.Type), c.StartDate, c.EndDate,
            ContractValues.CampaignStatus.ToContract(c.Status));
}
