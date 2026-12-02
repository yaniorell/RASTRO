using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Rastro.API.Modules.Organizations.DTOs;
using Rastro.API.Modules.Organizations.Services;
using Rastro.API.Shared.Constants;
using Rastro.API.Shared.Exceptions;
using Rastro.API.Shared.Responses;

namespace Rastro.API.Modules.Organizations.Controllers;

[ApiController]
[Route($"{ApiRoutes.Prefix}/organizations")]
public sealed class OrganizationsController(IOrganizationsService organizations) : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(PagedResult<OrganizacionDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<OrganizacionDto>>> List(
        [FromQuery] string? search,
        [FromQuery] PaginationQuery paging,
        CancellationToken cancellationToken)
    {
        var result = await organizations.ListPublicAsync(search, paging, cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(OrganizacionDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OrganizacionDto>> Get(int id, CancellationToken cancellationToken)
    {
        var organization = await organizations.GetPublicAsync(id, cancellationToken)
            ?? throw new NotFoundException("La organizacion no existe o aun no es publica.");
        return Ok(organization);
    }

    [HttpGet("{id:int}/publications")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IReadOnlyList<PublicacionDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<PublicacionDto>>> Publications(int id, CancellationToken cancellationToken)
        => Ok(await organizations.ListPublishedPublicationsAsync(id, cancellationToken));

    [HttpGet("{id:int}/campaigns")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IReadOnlyList<CampanaDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<CampanaDto>>> Campaigns(int id, CancellationToken cancellationToken)
        => Ok(await organizations.ListActiveCampaignsAsync(id, cancellationToken));

    [HttpGet("{id:int}/donation-channels")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IReadOnlyList<CanalDonacionDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<CanalDonacionDto>>> DonationChannels(int id, CancellationToken cancellationToken)
        => Ok(await organizations.ListActiveDonationChannelsAsync(id, cancellationToken));

    [HttpGet("{id:int}/needs")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IReadOnlyList<NecesidadDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<NecesidadDto>>> Needs(int id, CancellationToken cancellationToken)
        => Ok(await organizations.ListOpenNeedsAsync(id, cancellationToken));
}
