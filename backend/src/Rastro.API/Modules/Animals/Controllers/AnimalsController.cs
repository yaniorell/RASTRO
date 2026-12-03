using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Rastro.API.Infrastructure.Identity;
using Rastro.API.Modules.Animals.DTOs;
using Rastro.API.Modules.Animals.Services;
using Rastro.API.Shared.Constants;
using Rastro.API.Shared.Responses;

namespace Rastro.API.Modules.Animals.Controllers;

[ApiController]
[Authorize]
[Route($"{ApiRoutes.Prefix}/organizations/{{organizationId:int}}/animals")]
public sealed class AnimalsController(IAnimalsService animalsService) : ControllerBase
{
    [HttpGet]
    [RequireOrganizationRole(Roles.OrganizationAdmin, Roles.Veterinarian, Roles.Caregiver)]
    [ProducesResponseType(typeof(PagedResult<AnimalDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PagedResult<AnimalDto>>> List(
        int organizationId,
        [FromQuery] AnimalListQuery query,
        [FromQuery] PaginationQuery paging,
        CancellationToken cancellationToken)
    {
        var result = await animalsService.ListAsync(organizationId, query, paging, cancellationToken);
        return Ok(result);
    }

    [HttpGet("{animalId:int}")]
    [RequireOrganizationRole(Roles.OrganizationAdmin, Roles.Veterinarian, Roles.Caregiver)]
    [ProducesResponseType(typeof(AnimalDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AnimalDto>> Get(
        int organizationId,
        int animalId,
        CancellationToken cancellationToken) =>
        Ok(await animalsService.GetByIdAsync(organizationId, animalId, cancellationToken));

    [HttpPost]
    [RequireOrganizationRole(Roles.OrganizationAdmin, Roles.Veterinarian, Roles.Caregiver)]
    [ProducesResponseType(typeof(AnimalDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<AnimalDto>> Create(
        int organizationId,
        [FromBody] AnimalRequest request,
        CancellationToken cancellationToken)
    {
        var created = await animalsService.CreateAsync(organizationId, request, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, created);
    }

    [HttpPut("{animalId:int}")]
    [RequireOrganizationRole(Roles.OrganizationAdmin, Roles.Veterinarian, Roles.Caregiver)]
    [ProducesResponseType(typeof(AnimalDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<AnimalDto>> Update(
        int organizationId,
        int animalId,
        [FromBody] AnimalRequest request,
        CancellationToken cancellationToken) =>
        Ok(await animalsService.UpdateAsync(organizationId, animalId, request, cancellationToken));

    [HttpPost("{animalId:int}/void")]
    [RequireOrganizationRole(Roles.OrganizationAdmin, Roles.Veterinarian)]
    [ProducesResponseType(typeof(AnimalDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<AnimalDto>> Void(
        int organizationId,
        int animalId,
        [FromBody] AnularAnimalRequest request,
        CancellationToken cancellationToken) =>
        Ok(await animalsService.VoidAsync(organizationId, animalId, request, cancellationToken));

    [HttpGet("{animalId:int}/history")]
    [RequireOrganizationRole(Roles.OrganizationAdmin, Roles.Veterinarian, Roles.Caregiver)]
    [ProducesResponseType(typeof(IReadOnlyList<HistorialAnimalDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<HistorialAnimalDto>>> ListHistory(
        int organizationId,
        int animalId,
        CancellationToken cancellationToken) =>
        Ok(await animalsService.ListHistoryAsync(organizationId, animalId, cancellationToken));

    [HttpPost("{animalId:int}/history")]
    [RequireOrganizationRole(Roles.OrganizationAdmin, Roles.Veterinarian, Roles.Caregiver)]
    [ProducesResponseType(typeof(HistorialAnimalDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<HistorialAnimalDto>> AddGeneralEvent(
        int organizationId,
        int animalId,
        [FromBody] EventoGeneralRequest request,
        CancellationToken cancellationToken)
    {
        var created = await animalsService.AddGeneralEventAsync(organizationId, animalId, request, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, created);
    }

    [HttpPost("{animalId:int}/status")]
    [RequireOrganizationRole(Roles.OrganizationAdmin, Roles.Veterinarian)]
    [ProducesResponseType(typeof(AnimalDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<AnimalDto>> ChangeStatus(
        int organizationId,
        int animalId,
        [FromBody] CambiarEstadoAnimalRequest request,
        CancellationToken cancellationToken) =>
        Ok(await animalsService.ChangeStatusAsync(organizationId, animalId, request, cancellationToken));
}
