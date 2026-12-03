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
[RequireOrganizationRole(Roles.OrganizationAdmin, Roles.Veterinarian, Roles.Caregiver)]
[Route($"{ApiRoutes.Prefix}/organizations/{{organizationId:int}}/reports")]
public sealed class OrganizationCitizenReportsController(
    ICitizenReportsService reports,
    ICurrentUserService currentUser) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResult<ReporteCiudadanoResumenDto>>> List(
        int organizationId,
        [FromQuery] string? estado,
        [FromQuery] string? busqueda,
        [FromQuery] PaginationQuery paging,
        CancellationToken ct)
        => Ok(await reports.ListByOrganizationAsync(organizationId, estado, busqueda, paging, ct));

    [HttpGet("{reportId:int}")]
    public async Task<ActionResult<ReporteOrganizacionDetalleDto>> Get(int organizationId, int reportId, CancellationToken ct)
        => Ok(await reports.GetForReviewAsync(reportId, organizationId, ct));

    [HttpPut("{reportId:int}/transition")]
    public async Task<ActionResult<ReporteOrganizacionDetalleDto>> Transition(
        int organizationId,
        int reportId,
        [FromBody] CambiarEstadoReporteRequest request,
        CancellationToken ct)
        => Ok(await reports.TransitionAsync(currentUser.UserId!.Value, reportId, organizationId, request, ct));

    [HttpPost("{reportId:int}/derive")]
    public async Task<ActionResult<ReporteOrganizacionDetalleDto>> Derive(
        int organizationId,
        int reportId,
        [FromBody] AsignarReporteRequest request,
        CancellationToken ct)
        => Ok(await reports.DeriveAsync(currentUser.UserId!.Value, organizationId, reportId, request, ct));

    [HttpGet("{reportId:int}/evidences/{evidenceId:int}/file")]
    public async Task<IActionResult> DownloadEvidence(
        int organizationId,
        int reportId,
        int evidenceId,
        CancellationToken ct)
    {
        var download = await reports.OpenEvidenceFileAsync(
            currentUser.UserId!.Value,
            reportId,
            evidenceId,
            organizationId,
            ct);
        return File(download.Stream, download.ContentType, download.FileName);
    }
}
