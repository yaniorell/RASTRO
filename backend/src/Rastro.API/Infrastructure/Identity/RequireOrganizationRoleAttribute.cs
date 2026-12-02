using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Rastro.API.Shared.Constants;
using Rastro.API.Shared.Exceptions;
using Rastro.API.Shared.Interfaces;

namespace Rastro.API.Infrastructure.Identity;

/// <summary>
/// Declarative authorization filter for module endpoints scoped to an organization.
/// Resolves organizationId from route ("organizationId" or "idOrganizacion"), query, or X-Organization-Id header,
/// then validates active membership (or PlatformAdmin global role) directly against SQL Server.
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
public sealed class RequireOrganizationRoleAttribute : TypeFilterAttribute
{
    public RequireOrganizationRoleAttribute(params string[] allowedRoles)
        : base(typeof(OrganizationRoleAuthorizationFilter))
    {
        var effectiveRoles = allowedRoles.Length == 0
            ? Roles.OrganizationalRoles.ToArray()
            : allowedRoles;

        Arguments = [effectiveRoles];
    }

    private sealed class OrganizationRoleAuthorizationFilter(
        string[] allowedRoles,
        ICurrentUserService currentUser,
        IOrganizationAccessService organizationAccess) : IAsyncAuthorizationFilter
    {
        public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
        {
            if (!currentUser.IsAuthenticated || currentUser.UserId is null)
            {
                throw new UnauthorizedException();
            }

            if (currentUser.IsInGlobalRole(Roles.PlatformAdmin))
            {
                return;
            }

            var organizationId = ResolveOrganizationId(context.HttpContext)
                ?? throw new BadRequestException(
                    $"Se requiere especificar el identificador de organización (ruta, query o cabecera {ApiRoutes.OrganizationHeader}).");

            await organizationAccess.EnsureOrganizationAccessAsync(
                currentUser.UserId.Value,
                organizationId,
                allowedRoles,
                context.HttpContext.RequestAborted);
        }

        private static int? ResolveOrganizationId(HttpContext httpContext)
        {
            if (TryParseInt(httpContext.GetRouteValue("organizationId")?.ToString(), out var routeId) ||
                TryParseInt(httpContext.GetRouteValue("idOrganizacion")?.ToString(), out routeId))
            {
                return routeId;
            }

            if (TryParseInt(httpContext.Request.Query["organizationId"].FirstOrDefault(), out var queryId) ||
                TryParseInt(httpContext.Request.Query["idOrganizacion"].FirstOrDefault(), out queryId))
            {
                return queryId;
            }

            if (TryParseInt(httpContext.Request.Headers[ApiRoutes.OrganizationHeader].FirstOrDefault(), out var headerId))
            {
                return headerId;
            }

            return null;
        }

        private static bool TryParseInt(string? raw, out int value) =>
            int.TryParse(raw, out value) && value > 0;
    }
}
