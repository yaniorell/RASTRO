using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Rastro.API.Modules.Citizens.DTOs;
using Rastro.API.Modules.Citizens.Services;
using Rastro.API.Shared.Constants;
using Rastro.API.Shared.Exceptions;
using Rastro.API.Shared.Interfaces;
using Rastro.API.Shared.Responses;

namespace Rastro.API.Modules.Citizens.Controllers;

[ApiController]
[Authorize]
[Route($"{ApiRoutes.Prefix}/citizens/me")]
public sealed class CitizensController(
    ICitizenProfileService profiles,
    ICitizenReportsService reports,
    IParticipationService participation,
    ICurrentUserService currentUser) : ControllerBase
{
    [HttpGet("profile")]
    [Authorize(Policy = Policies.RequireCitizen)]
    public async Task<ActionResult<PerfilCiudadanoDto>> GetProfile(CancellationToken ct)
        => Ok(await profiles.GetOwnProfileAsync(RequireUserId(), ct));

    [HttpPut("profile")]
    [Authorize(Policy = Policies.RequireCitizen)]
    public async Task<ActionResult<PerfilCiudadanoDto>> UpdateProfile(
        [FromBody] ActualizarPerfilCiudadanoRequest request,
        CancellationToken ct)
        => Ok(await profiles.UpsertOwnProfileAsync(RequireUserId(), request, ct));

    [HttpGet("reports")]
    [Authorize(Policy = Policies.RequireCitizen)]
    public async Task<ActionResult<PagedResult<ReporteCiudadanoResumenDto>>> ListReports(
        [FromQuery] string? estado,
        [FromQuery] string? busqueda,
        [FromQuery] PaginationQuery paging,
        CancellationToken ct)
        => Ok(await reports.ListOwnAsync(RequireUserId(), estado, busqueda, paging, ct));

    [HttpPost("reports")]
    [Authorize(Policy = Policies.RequireCitizen)]
    public async Task<ActionResult<ReporteCiudadanoDetalleDto>> CreateReport(
        [FromBody] CrearReporteCiudadanoRequest request,
        CancellationToken ct)
        => StatusCode(StatusCodes.Status201Created, await reports.CreateAsync(RequireUserId(), request, ct));

    [HttpGet("reports/{reportId:int}")]
    [Authorize(Policy = Policies.RequireCitizen)]
    public async Task<ActionResult<ReporteCiudadanoDetalleDto>> GetReport(int reportId, CancellationToken ct)
        => Ok(await reports.GetOwnAsync(RequireUserId(), reportId, ct));

    [HttpPost("reports/{reportId:int}/complement")]
    [Authorize(Policy = Policies.RequireCitizen)]
    public async Task<ActionResult<ReporteCiudadanoDetalleDto>> ComplementReport(
        int reportId,
        [FromBody] ComplementarReporteRequest request,
        CancellationToken ct)
        => Ok(await reports.ComplementOwnAsync(RequireUserId(), reportId, request, ct));

    [HttpPost("reports/{reportId:int}/cancel")]
    [Authorize(Policy = Policies.RequireCitizen)]
    public async Task<ActionResult<ReporteCiudadanoDetalleDto>> CancelReport(
        int reportId,
        [FromBody] CancelarReporteRequest request,
        CancellationToken ct)
        => Ok(await reports.CancelOwnAsync(RequireUserId(), reportId, request, ct));

    [HttpPost("reports/{reportId:int}/evidences")]
    [Authorize(Policy = Policies.RequireCitizen)]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(LocalReportEvidenceStorage.MaxFileSizeBytes)]
    public async Task<ActionResult<EvidenciaReporteDto>> UploadEvidence(
        int reportId,
        IFormFile file,
        [FromForm] string? caption,
        CancellationToken ct)
        => StatusCode(StatusCodes.Status201Created,
            await reports.UploadEvidenceAsync(RequireUserId(), reportId, file, caption, ct));

    [HttpGet("reports/{reportId:int}/evidences/{evidenceId:int}/file")]
    [Authorize(Policy = Policies.RequireCitizen)]
    public async Task<IActionResult> DownloadEvidence(int reportId, int evidenceId, CancellationToken ct)
    {
        var download = await reports.OpenEvidenceFileAsync(RequireUserId(), reportId, evidenceId, null, ct);
        return File(download.Stream, download.ContentType, download.FileName);
    }

    [HttpGet("participations")]
    [Authorize(Policy = Policies.RequireCitizen)]
    public async Task<ActionResult<PagedResult<SolicitudParticipacionDto>>> ListParticipations(
        [FromQuery] string? estado,
        [FromQuery] PaginationQuery paging,
        CancellationToken ct)
        => Ok(await participation.ListOwnAsync(RequireUserId(), estado, paging, ct));

    [HttpPost("participations")]
    [Authorize(Policy = Policies.RequireCitizen)]
    public async Task<ActionResult<SolicitudParticipacionDto>> CreateParticipation(
        [FromBody] CrearSolicitudParticipacionRequest request,
        CancellationToken ct)
        => StatusCode(StatusCodes.Status201Created,
            await participation.CreateAsync(RequireUserId(), request, ct));

    [HttpPost("participations/{requestId:int}/cancel")]
    [Authorize(Policy = Policies.RequireCitizen)]
    public async Task<ActionResult<SolicitudParticipacionDto>> CancelParticipation(int requestId, CancellationToken ct)
        => Ok(await participation.CancelOwnAsync(RequireUserId(), requestId, ct));

    private int RequireUserId() => currentUser.UserId
        ?? throw new UnauthorizedException("Debes iniciar sesión para realizar esta operación.");
}
