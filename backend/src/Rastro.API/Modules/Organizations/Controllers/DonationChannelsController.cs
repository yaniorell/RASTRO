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
[Route($"{ApiRoutes.Prefix}/organizations/{{organizationId:int}}/manage/donation-channels")]
public sealed class DonationChannelsController(IDonationChannelsService channels) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<CanalDonacionDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<CanalDonacionDto>>> List(int organizationId, CancellationToken cancellationToken)
        => Ok(await channels.ListAsync(organizationId, cancellationToken));

    [HttpPost]
    [ProducesResponseType(typeof(CanalDonacionDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<CanalDonacionDto>> Create(
        int organizationId,
        [FromBody] CanalDonacionRequest request,
        CancellationToken cancellationToken)
    {
        var created = await channels.CreateAsync(organizationId, request, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, created);
    }

    [HttpPut("{channelId:int}")]
    [ProducesResponseType(typeof(CanalDonacionDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CanalDonacionDto>> Update(
        int organizationId,
        int channelId,
        [FromBody] CanalDonacionRequest request,
        CancellationToken cancellationToken)
        => Ok(await channels.UpdateAsync(organizationId, channelId, request, cancellationToken));

    [HttpDelete("{channelId:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int organizationId, int channelId, CancellationToken cancellationToken)
    {
        await channels.DeleteAsync(organizationId, channelId, cancellationToken);
        return NoContent();
    }
}
