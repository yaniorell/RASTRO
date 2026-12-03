using Rastro.API.Modules.Citizens.DTOs;
using Rastro.API.Shared.Responses;

namespace Rastro.API.Modules.Citizens.Services;

public sealed record EvidenceFileDownload(
    Stream Stream,
    string ContentType,
    string FileName);

public interface ICitizenReportsService
{
    Task<ReporteCiudadanoDetalleDto> CreateAsync(
        int reporterUserId,
        CrearReporteCiudadanoRequest request,
        CancellationToken cancellationToken = default);

    Task<PagedResult<ReporteCiudadanoResumenDto>> ListOwnAsync(
        int reporterUserId,
        string? estado,
        string? busqueda,
        PaginationQuery paging,
        CancellationToken cancellationToken = default);

    Task<ReporteCiudadanoDetalleDto> GetOwnAsync(
        int reporterUserId,
        int reportId,
        CancellationToken cancellationToken = default);

    Task<ReporteCiudadanoDetalleDto> ComplementOwnAsync(
        int reporterUserId,
        int reportId,
        ComplementarReporteRequest request,
        CancellationToken cancellationToken = default);

    Task<ReporteCiudadanoDetalleDto> CancelOwnAsync(
        int reporterUserId,
        int reportId,
        CancelarReporteRequest request,
        CancellationToken cancellationToken = default);

    Task<EvidenciaReporteDto> UploadEvidenceAsync(
        int reporterUserId,
        int reportId,
        IFormFile file,
        string? caption,
        CancellationToken cancellationToken = default);

    Task<EvidenceFileDownload> OpenEvidenceFileAsync(
        int requesterUserId,
        int reportId,
        int evidenceId,
        int? scopedOrganizationId,
        CancellationToken cancellationToken = default);

    Task<PagedResult<ReporteCiudadanoResumenDto>> ListByOrganizationAsync(
        int organizationId,
        string? estado,
        string? busqueda,
        PaginationQuery paging,
        CancellationToken cancellationToken = default);

    Task<PagedResult<ReporteCiudadanoResumenDto>> ListAllForAdminAsync(
        string? estado,
        int? idOrganizacion,
        string? busqueda,
        PaginationQuery paging,
        CancellationToken cancellationToken = default);

    Task<ReporteOrganizacionDetalleDto> GetForReviewAsync(
        int reportId,
        int? scopedOrganizationId,
        CancellationToken cancellationToken = default);

    Task<ReporteOrganizacionDetalleDto> TransitionAsync(
        int actorUserId,
        int reportId,
        int? scopedOrganizationId,
        CambiarEstadoReporteRequest request,
        CancellationToken cancellationToken = default);

    Task<ReporteOrganizacionDetalleDto> AssignAsync(
        int adminUserId,
        int reportId,
        AsignarReporteRequest request,
        CancellationToken cancellationToken = default);

    Task<ReporteOrganizacionDetalleDto> DeriveAsync(
        int actorUserId,
        int sourceOrganizationId,
        int reportId,
        AsignarReporteRequest request,
        CancellationToken cancellationToken = default);
}
