using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Rastro.API.Infrastructure.Identity;
using Rastro.API.Modules.Organizations.DTOs;
using Rastro.API.Modules.Organizations.Services;
using Rastro.API.Shared.Constants;

namespace Rastro.API.Modules.Organizations.Controllers;

[ApiController]
[Authorize]
[RequireOrganizationRole(Roles.OrganizationAdmin)]
[Route($"{ApiRoutes.Prefix}/organizations/{{organizationId:int}}/manage/campaigns")]
public sealed class CampaignsController(ICampaignsService campaigns) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<CampanaDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<CampanaDto>>> List(int organizationId, CancellationToken cancellationToken)
        => Ok(await campaigns.ListAsync(organizationId, cancellationToken));

    [HttpPost]
    [ProducesResponseType(typeof(CampanaDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<CampanaDto>> Create(
        int organizationId,
        [FromBody] CampanaRequest request,
        CancellationToken cancellationToken)
    {
        var created = await campaigns.CreateAsync(organizationId, request, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, created);
    }

    [HttpPut("{campaignId:int}")]
    [ProducesResponseType(typeof(CampanaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CampanaDto>> Update(
        int organizationId,
        int campaignId,
        [FromBody] CampanaRequest request,
        CancellationToken cancellationToken)
        => Ok(await campaigns.UpdateAsync(organizationId, campaignId, request, cancellationToken));

    [HttpDelete("{campaignId:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int organizationId, int campaignId, CancellationToken cancellationToken)
    {
        await campaigns.DeleteAsync(organizationId, campaignId, cancellationToken);
        return NoContent();
    }
}
