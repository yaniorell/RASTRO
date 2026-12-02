using Microsoft.EntityFrameworkCore;
using Rastro.API.Infrastructure.Identity;
using Rastro.API.Infrastructure.Persistence;
using Rastro.API.Modules.Organizations.DTOs;
using Rastro.API.Modules.Organizations.Entities;
using Rastro.API.Shared.Responses;

namespace Rastro.API.Modules.Organizations.Services;

public sealed class OrganizationsService(AppDbContext db) : IOrganizationsService
{
    // Una organizacion es publica solo si esta activa y fue aprobada en la revision.
    private IQueryable<Organization> PublicOrganizations() =>
        db.Set<Organization>().AsNoTracking().Where(o => o.IsActive && o.ReviewStatus == "aprobada");

    private Task<bool> IsPublicAsync(int organizationId, CancellationToken ct) =>
        PublicOrganizations().AnyAsync(o => o.Id == organizationId, ct);

    public async Task<PagedResult<OrganizacionDto>> ListPublicAsync(
        string? search, PaginationQuery paging, CancellationToken ct)
    {
        var query =
            from o in PublicOrganizations()
            join pr in db.Set<OrganizationProfile>().AsNoTracking() on o.Id equals pr.OrganizationId into profiles
            from profile in profiles.DefaultIfEmpty()
            select new { Organization = o, Profile = profile };

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(x => x.Organization.Name.Contains(search));
        }

        var total = await query.CountAsync(ct);

        var rows = await query
            .OrderBy(x => x.Organization.Name)
            .Skip(paging.Skip)
            .Take(paging.NormalizedPageSize)
            .ToListAsync(ct);

        var items = rows.Select(x => ToDto(x.Organization, x.Profile)).ToList();
        return PagedResult<OrganizacionDto>.Create(items, total, paging.NormalizedPage, paging.NormalizedPageSize);
    }

    public async Task<OrganizacionDto?> GetPublicAsync(int organizationId, CancellationToken ct)
    {
        var organization = await PublicOrganizations().FirstOrDefaultAsync(o => o.Id == organizationId, ct);
        if (organization is null)
        {
            return null;
        }

        var profile = await db.Set<OrganizationProfile>().AsNoTracking()
            .FirstOrDefaultAsync(p => p.OrganizationId == organizationId, ct);
        return ToDto(organization, profile);
    }

    public async Task<IReadOnlyList<PublicacionDto>> ListPublishedPublicationsAsync(int organizationId, CancellationToken ct)
    {
        if (!await IsPublicAsync(organizationId, ct))
        {
            return [];
        }

        var rows = await db.Set<Publication>().AsNoTracking()
            .Where(p => p.OrganizationId == organizationId && p.Status == "published")
            .OrderByDescending(p => p.PublishedAtUtc)
            .ToListAsync(ct);

        return rows.Select(p => new PublicacionDto(
            p.Id, p.OrganizationId, p.AuthorUserId, p.Title, p.Content, p.Type, p.ImageUrl,
            p.PublishedAtUtc, ContractValues.PublicationStatus.ToContract(p.Status))).ToList();
    }

    public async Task<IReadOnlyList<CampanaDto>> ListActiveCampaignsAsync(int organizationId, CancellationToken ct)
    {
        if (!await IsPublicAsync(organizationId, ct))
        {
            return [];
        }

        var rows = await db.Set<Campaign>().AsNoTracking()
            .Where(c => c.OrganizationId == organizationId && c.Status == "active")
            .OrderByDescending(c => c.StartDate)
            .ToListAsync(ct);

        return rows.Select(c => new CampanaDto(
            c.Id, c.OrganizationId, c.Title, c.Description,
            ContractValues.CampaignType.ToContract(c.Type), c.StartDate, c.EndDate,
            ContractValues.CampaignStatus.ToContract(c.Status))).ToList();
    }

    public async Task<IReadOnlyList<CanalDonacionDto>> ListActiveDonationChannelsAsync(int organizationId, CancellationToken ct)
    {
        if (!await IsPublicAsync(organizationId, ct))
        {
            return [];
        }

        var rows = await db.Set<DonationChannel>().AsNoTracking()
            .Where(d => d.OrganizationId == organizationId && d.IsActive)
            .OrderBy(d => d.Id)
            .ToListAsync(ct);

        return rows.Select(d => new CanalDonacionDto(
            d.Id, d.OrganizationId, ContractValues.DonationChannelType.ToContract(d.Type),
            d.Detail, d.IsActive)).ToList();
    }

    public async Task<IReadOnlyList<NecesidadDto>> ListOpenNeedsAsync(int organizationId, CancellationToken ct)
    {
        if (!await IsPublicAsync(organizationId, ct))
        {
            return [];
        }

        var rows = await db.Set<Need>().AsNoTracking()
            .Where(n => n.OrganizationId == organizationId && n.Status == "open")
            .OrderBy(n => n.Priority == "high" ? 0 : n.Priority == "medium" ? 1 : 2)
            .ThenBy(n => n.Id)
            .ToListAsync(ct);

        return rows.Select(n => new NecesidadDto(
            n.Id, n.OrganizationId, n.Description,
            ContractValues.NeedPriority.ToContract(n.Priority),
            ContractValues.NeedStatus.ToContract(n.Status))).ToList();
    }

    private static OrganizacionDto ToDto(Organization o, OrganizationProfile? p) =>
        new(o.Id, o.Name, p?.Description, p?.Address, p?.Phone, o.Email, p?.LogoUrl,
            o.ReviewStatus, o.CreatedAtUtc);
}
