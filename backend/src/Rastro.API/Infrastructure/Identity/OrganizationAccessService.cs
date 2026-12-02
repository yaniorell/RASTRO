using Microsoft.EntityFrameworkCore;
using Rastro.API.Infrastructure.Persistence;
using Rastro.API.Shared.Constants;
using Rastro.API.Shared.Exceptions;
using Rastro.API.Shared.Interfaces;

namespace Rastro.API.Infrastructure.Identity;

public sealed class OrganizationAccessService(AppDbContext dbContext) : IOrganizationAccessService
{
    public async Task<IReadOnlyList<OrganizationMembershipInfo>> GetUserMembershipsAsync(
        int userId,
        CancellationToken cancellationToken = default)
    {
        // Deterministic ordering: earliest membership first, then by OrganizationId ascending.
        return await dbContext.OrganizationMembers
            .AsNoTracking()
            .Where(m => m.UserId == userId && m.IsActive && m.Organization.IsActive)
            .OrderBy(m => m.JoinedAtUtc)
            .ThenBy(m => m.OrganizationId)
            .Select(m => new OrganizationMembershipInfo(
                m.OrganizationId,
                m.Organization.Name,
                m.Organization.ReviewStatus,
                m.Role,
                m.JoinedAtUtc))
            .ToListAsync(cancellationToken);
    }

    public async Task<OrganizationMembershipInfo?> ResolveActiveOrganizationAsync(
        int userId,
        int? requestedOrganizationId,
        bool isPlatformAdmin,
        CancellationToken cancellationToken = default)
    {
        var memberships = await GetUserMembershipsAsync(userId, cancellationToken);

        if (requestedOrganizationId.HasValue)
        {
            var matched = memberships.FirstOrDefault(m => m.IdOrganizacion == requestedOrganizationId.Value);
            if (matched is not null)
            {
                return matched;
            }

            if (isPlatformAdmin)
            {
                var org = await dbContext.Organizations
                    .AsNoTracking()
                    .Where(o => o.Id == requestedOrganizationId.Value && o.IsActive)
                    .Select(o => new OrganizationMembershipInfo(
                        o.Id,
                        o.Name,
                        o.ReviewStatus,
                        Roles.PlatformAdmin,
                        o.CreatedAtUtc))
                    .FirstOrDefaultAsync(cancellationToken);

                return org ?? throw new NotFoundException(
                    $"La organización {requestedOrganizationId.Value} no existe o está inactiva.");
            }

            throw new ForbiddenException(
                $"No tienes una membresía activa en la organización {requestedOrganizationId.Value}.");
        }

        // Deterministic fallback when no organizationId is supplied:
        // earliest active membership (JoinedAtUtc ASC, OrganizationId ASC).
        return memberships.FirstOrDefault();
    }

    public async Task<bool> HasOrganizationAccessAsync(
        int userId,
        int organizationId,
        IReadOnlyCollection<string> allowedOrganizationRoles,
        CancellationToken cancellationToken = default)
    {
        var isPlatformAdmin = await dbContext.UserRoles
            .Join(dbContext.Roles, ur => ur.RoleId, r => r.Id, (ur, r) => new { ur.UserId, r.Name })
            .AnyAsync(x => x.UserId == userId && x.Name == Roles.PlatformAdmin, cancellationToken);

        if (isPlatformAdmin)
        {
            return await dbContext.Organizations
                .AsNoTracking()
                .AnyAsync(o => o.Id == organizationId && o.IsActive, cancellationToken);
        }

        return await dbContext.OrganizationMembers
            .AsNoTracking()
            .AnyAsync(
                m => m.UserId == userId
                     && m.OrganizationId == organizationId
                     && m.IsActive
                     && m.Organization.IsActive
                     && allowedOrganizationRoles.Contains(m.Role),
                cancellationToken);
    }

    public async Task EnsureOrganizationAccessAsync(
        int userId,
        int organizationId,
        IReadOnlyCollection<string> allowedOrganizationRoles,
        CancellationToken cancellationToken = default)
    {
        var hasAccess = await HasOrganizationAccessAsync(
            userId,
            organizationId,
            allowedOrganizationRoles,
            cancellationToken);

        if (!hasAccess)
        {
            throw new ForbiddenException(
                "No cuentas con permisos activos en la organización solicitada.");
        }
    }
}
