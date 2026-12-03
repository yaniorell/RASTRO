using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Rastro.API.Infrastructure.Identity;
using Rastro.API.Modules.Citizens.DTOs;
using Rastro.API.Modules.Citizens.Services;
using Rastro.API.Shared.Constants;
using Rastro.API.Shared.Interfaces;
using Rastro.API.Shared.Responses;

namespace Rastro.API.Modules.Citizens.Controllers;

[ApiController]
[Authorize]
[RequireOrganizationRole(Roles.OrganizationAdmin)]
[Route($"{ApiRoutes.Prefix}/organizations/{{organizationId:int}}/participations")]
public sealed class OrganizationParticipationController(
    IParticipationService participation,
    ICurrentUserService currentUser) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResult<SolicitudParticipacionDto>>> List(
        int organizationId,
        [FromQuery] string? estado,
        [FromQuery] PaginationQuery paging,
        CancellationToken ct)
        => Ok(await participation.ListByOrganizationAsync(organizationId, estado, paging, ct));

    [HttpPut("{requestId:int}/resolve")]
    public async Task<ActionResult<SolicitudParticipacionDto>> Resolve(
        int organizationId,
        int requestId,
        [FromBody] ResolverSolicitudParticipacionRequest request,
        CancellationToken ct)
        => Ok(await participation.ResolveAsync(
            currentUser.UserId!.Value,
            organizationId,
            requestId,
            request,
            ct));
}
