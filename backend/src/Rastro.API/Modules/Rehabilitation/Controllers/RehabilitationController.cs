using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Rastro.API.Infrastructure.Identity;
using Rastro.API.Modules.Rehabilitation.DTOs;
using Rastro.API.Modules.Rehabilitation.Services;
using Rastro.API.Shared.Constants;
using Rastro.API.Shared.Responses;

namespace Rastro.API.Modules.Rehabilitation.Controllers;

[ApiController]
[Authorize]
[RequireOrganizationRole(Roles.OrganizationAdmin, Roles.Veterinarian, Roles.Caregiver)]
[Route($"{ApiRoutes.Prefix}/organizations/{{organizationId:int}}/rehabilitation")]
public sealed class RehabilitationController(IRehabilitationService rehabilitationService) : ControllerBase
{
    [HttpGet("processes")]
    [ProducesResponseType(typeof(PagedResult<RehabilitationProcessResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<RehabilitationProcessResponse>>> ListProcesses(
        int organizationId,
        [FromQuery] PaginationQuery pagination,
        [FromQuery] string? search,
        CancellationToken cancellationToken)
    {
        var result = await rehabilitationService.ListProcessesAsync(
            organizationId,
            pagination,
            search,
            cancellationToken);
        return Ok(result);
    }

    [HttpGet("processes/{id:int}")]
    [ProducesResponseType(typeof(RehabilitationProcessResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RehabilitationProcessResponse>> GetProcess(
        int organizationId,
        int id,
        CancellationToken cancellationToken)
    {
        var result = await rehabilitationService.GetProcessAsync(organizationId, id, cancellationToken);
        return Ok(result);
    }

    [HttpPost("processes")]
    [ProducesResponseType(typeof(RehabilitationProcessResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<RehabilitationProcessResponse>> CreateProcess(
        int organizationId,
        [FromBody] CreateRehabilitationProcessRequest request,
        CancellationToken cancellationToken)
    {
        var created = await rehabilitationService.CreateProcessAsync(
            organizationId,
            request,
            cancellationToken);
        return CreatedAtAction(
            nameof(GetProcess),
            new { organizationId, id = created.IdProceso },
            created);
    }

    [HttpGet("destinations")]
    [ProducesResponseType(typeof(PagedResult<FinalDestinationResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<FinalDestinationResponse>>> ListDestinations(
        int organizationId,
        [FromQuery] PaginationQuery pagination,
        CancellationToken cancellationToken)
    {
        var result = await rehabilitationService.ListDestinationsAsync(
            organizationId,
            pagination,
            cancellationToken);
        return Ok(result);
    }

    [HttpGet("destinations/{id:int}")]
    [ProducesResponseType(typeof(FinalDestinationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<FinalDestinationResponse>> GetDestination(
        int organizationId,
        int id,
        CancellationToken cancellationToken)
    {
        var result = await rehabilitationService.GetDestinationAsync(organizationId, id, cancellationToken);
        return Ok(result);
    }

    [HttpPost("destinations")]
    [ProducesResponseType(typeof(FinalDestinationResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<FinalDestinationResponse>> CreateDestination(
        int organizationId,
        [FromBody] CreateFinalDestinationRequest request,
        CancellationToken cancellationToken)
    {
        var created = await rehabilitationService.CreateDestinationAsync(
            organizationId,
            request,
            cancellationToken);
        return CreatedAtAction(
            nameof(GetDestination),
            new { organizationId, id = created.IdDestino },
            created);
    }
}
