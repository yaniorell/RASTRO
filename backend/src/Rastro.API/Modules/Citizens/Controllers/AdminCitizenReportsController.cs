using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Rastro.API.Modules.Citizens.DTOs;
using Rastro.API.Modules.Citizens.Services;
using Rastro.API.Shared.Constants;
using Rastro.API.Shared.Interfaces;
using Rastro.API.Shared.Responses;

namespace Rastro.API.Modules.Citizens.Controllers;

[ApiController]
[Authorize(Policy = Policies.RequirePlatformAdmin)]
[Route($"{ApiRoutes.Prefix}/admin/reports")]
public sealed class AdminCitizenReportsController(
    ICitizenReportsService reports,
    ICurrentUserService currentUser) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResult<ReporteCiudadanoResumenDto>>> List(
        [FromQuery] string? estado,
        [FromQuery] int? idOrganizacion,
        [FromQuery] string? busqueda,
        [FromQuery] PaginationQuery paging,
        CancellationToken ct)
        => Ok(await reports.ListAllForAdminAsync(estado, idOrganizacion, busqueda, paging, ct));

    [HttpGet("{reportId:int}")]
    public async Task<ActionResult<ReporteOrganizacionDetalleDto>> Get(int reportId, CancellationToken ct)
        => Ok(await reports.GetForReviewAsync(reportId, null, ct));

    [HttpPost("{reportId:int}/assign")]
    public async Task<ActionResult<ReporteOrganizacionDetalleDto>> Assign(
        int reportId,
        [FromBody] AsignarReporteRequest request,
        CancellationToken ct)
        => Ok(await reports.AssignAsync(currentUser.UserId!.Value, reportId, request, ct));

    [HttpGet("{reportId:int}/evidences/{evidenceId:int}/file")]
    public async Task<IActionResult> DownloadEvidence(int reportId, int evidenceId, CancellationToken ct)
    {
        var download = await reports.OpenEvidenceFileAsync(currentUser.UserId!.Value, reportId, evidenceId, null, ct);
        return File(download.Stream, download.ContentType, download.FileName);
    }

    [HttpPut("{reportId:int}/transition")]
    public async Task<ActionResult<ReporteOrganizacionDetalleDto>> Transition(
        int reportId,
        [FromBody] CambiarEstadoReporteRequest request,
        CancellationToken ct)
        => Ok(await reports.TransitionAsync(currentUser.UserId!.Value, reportId, null, request, ct));
}
