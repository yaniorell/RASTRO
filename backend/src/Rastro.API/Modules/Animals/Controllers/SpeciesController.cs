using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Rastro.API.Modules.Animals.DTOs;
using Rastro.API.Modules.Animals.Services;
using Rastro.API.Shared.Constants;
using Rastro.API.Shared.Responses;

namespace Rastro.API.Modules.Animals.Controllers;

[ApiController]
[Authorize]
[Route($"{ApiRoutes.Prefix}/species")]
public sealed class SpeciesController(ISpeciesService speciesService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<EspecieDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<PagedResult<EspecieDto>>> List(
        [FromQuery] string? search,
        [FromQuery] bool? activo,
        [FromQuery] PaginationQuery paging,
        CancellationToken cancellationToken)
    {
        var result = await speciesService.ListAsync(search, activo, paging, cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(EspecieDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EspecieDto>> Get(int id, CancellationToken cancellationToken) =>
        Ok(await speciesService.GetByIdAsync(id, cancellationToken));

    [HttpPost]
    [Authorize(Policy = Policies.RequirePlatformAdmin)]
    [ProducesResponseType(typeof(EspecieDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<EspecieDto>> Create(
        [FromBody] EspecieRequest request,
        CancellationToken cancellationToken)
    {
        var created = await speciesService.CreateAsync(request, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, created);
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = Policies.RequirePlatformAdmin)]
    [ProducesResponseType(typeof(EspecieDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<EspecieDto>> Update(
        int id,
        [FromBody] EspecieRequest request,
        CancellationToken cancellationToken) =>
        Ok(await speciesService.UpdateAsync(id, request, cancellationToken));

    [HttpPost("{id:int}/status")]
    [Authorize(Policy = Policies.RequirePlatformAdmin)]
    [ProducesResponseType(typeof(EspecieDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EspecieDto>> SetActive(
        int id,
        [FromBody] EspecieActivaRequest request,
        CancellationToken cancellationToken) =>
        Ok(await speciesService.SetActiveAsync(id, request, cancellationToken));
}
