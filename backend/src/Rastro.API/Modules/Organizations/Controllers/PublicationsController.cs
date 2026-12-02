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
[Route($"{ApiRoutes.Prefix}/organizations/{{organizationId:int}}/manage/publications")]
public sealed class PublicationsController(IPublicationsService publications) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<PublicacionDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<PublicacionDto>>> List(int organizationId, CancellationToken cancellationToken)
        => Ok(await publications.ListAsync(organizationId, cancellationToken));

    [HttpPost]
    [ProducesResponseType(typeof(PublicacionDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PublicacionDto>> Create(
        int organizationId,
        [FromBody] PublicacionRequest request,
        CancellationToken cancellationToken)
    {
        var created = await publications.CreateAsync(organizationId, request, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, created);
    }

    [HttpPut("{publicationId:int}")]
    [ProducesResponseType(typeof(PublicacionDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PublicacionDto>> Update(
        int organizationId,
        int publicationId,
        [FromBody] PublicacionRequest request,
        CancellationToken cancellationToken)
        => Ok(await publications.UpdateAsync(organizationId, publicationId, request, cancellationToken));

    [HttpDelete("{publicationId:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int organizationId, int publicationId, CancellationToken cancellationToken)
    {
        await publications.DeleteAsync(organizationId, publicationId, cancellationToken);
        return NoContent();
    }
}
