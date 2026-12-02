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
[Route($"{ApiRoutes.Prefix}/organizations/{{organizationId:int}}/manage/needs")]
public sealed class NeedsController(INeedsService needs) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<NecesidadDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<NecesidadDto>>> List(int organizationId, CancellationToken cancellationToken)
        => Ok(await needs.ListAsync(organizationId, cancellationToken));

    [HttpPost]
    [ProducesResponseType(typeof(NecesidadDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<NecesidadDto>> Create(
        int organizationId,
        [FromBody] NecesidadRequest request,
        CancellationToken cancellationToken)
    {
        var created = await needs.CreateAsync(organizationId, request, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, created);
    }

    [HttpPut("{needId:int}")]
    [ProducesResponseType(typeof(NecesidadDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<NecesidadDto>> Update(
        int organizationId,
        int needId,
        [FromBody] NecesidadRequest request,
        CancellationToken cancellationToken)
        => Ok(await needs.UpdateAsync(organizationId, needId, request, cancellationToken));

    [HttpDelete("{needId:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int organizationId, int needId, CancellationToken cancellationToken)
    {
        await needs.DeleteAsync(organizationId, needId, cancellationToken);
        return NoContent();
    }
}
