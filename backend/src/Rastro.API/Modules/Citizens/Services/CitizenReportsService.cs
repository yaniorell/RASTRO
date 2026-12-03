using Microsoft.EntityFrameworkCore;
using Rastro.API.Infrastructure.Identity;
using Rastro.API.Infrastructure.Persistence;
using Rastro.API.Modules.Citizens.DTOs;
using Rastro.API.Modules.Citizens.Entities;
using Rastro.API.Shared.Constants;
using Rastro.API.Shared.Exceptions;
using Rastro.API.Shared.Interfaces;
using Rastro.API.Shared.Responses;

namespace Rastro.API.Modules.Citizens.Services;

public static class CitizenReportStateMachine
{
    private static readonly HashSet<string> TerminalStatuses =
    [
        "resolved",
        "rejected",
        "cancelled"
    ];

    private static readonly Dictionary<string, HashSet<string>> ReviewTransitions = new(StringComparer.Ordinal)
    {
        ["received"] = ["in_review", "needs_info", "accepted", "resolved", "rejected"],
        ["in_review"] = ["needs_info", "accepted", "resolved", "rejected"],
        ["needs_info"] = ["in_review", "accepted", "resolved", "rejected"],
        ["derived"] = ["in_review", "needs_info", "accepted", "resolved", "rejected"],
        ["accepted"] = ["resolved", "rejected"],
        ["linked"] = ["resolved"]
    };

    public static bool IsTerminal(string dbStatus) => TerminalStatuses.Contains(dbStatus);

    public static bool CanCitizenCancel(string dbStatus) =>
        dbStatus is "received" or "needs_info";

    public static bool CanCitizenComplement(string dbStatus) =>
        dbStatus is "received" or "needs_info";

    public static bool CanReviewTransition(string currentDbStatus, string nextDbStatus) =>
        ReviewTransitions.TryGetValue(currentDbStatus, out var allowed) && allowed.Contains(nextDbStatus);

    public static bool CanAssignOrDerive(string currentDbStatus) =>
        currentDbStatus is "received" or "in_review" or "needs_info" or "derived" or "accepted";
}

public sealed class CitizenReportsService(
    AppDbContext db,
    IReportEvidenceStorage evidenceStorage,
    ICurrentUserService currentUser,
    IOrganizationAccessService organizationAccess,
    IDateTimeProvider dateTimeProvider) : ICitizenReportsService, ICitizenReportIntegrationService
{
    public const int MaxEvidencesPerReport = 4;

    public async Task<ReporteCiudadanoDetalleDto> CreateAsync(
        int reporterUserId,
        CrearReporteCiudadanoRequest request,
        CancellationToken cancellationToken = default)
    {
        var dbIncidentType = CitizenContractValues.IncidentTypes.ToDatabase(request.TipoIncidente)
            ?? throw new BadRequestException("El tipo de incidente especificado no es válido.");

        if (request.Latitud.HasValue != request.Longitud.HasValue)
        {
            throw new BadRequestException("Debes proporcionar tanto la latitud como la longitud, o dejar ambas vacías.");
        }

        var now = dateTimeProvider.UtcNow;
        var observedAtUtc = NormalizeUtc(request.FechaObservacionUtc);
        if (observedAtUtc > now.AddMinutes(10))
        {
            throw new BadRequestException("La fecha de observación no puede estar en el futuro.");
        }

        if (request.IdOrganizacionSugerida.HasValue)
        {
            await EnsureApprovedOrganizationAsync(request.IdOrganizacionSugerida.Value, cancellationToken);
        }

        var report = new CitizenReport
        {
            TrackingCode = Guid.NewGuid(),
            ReporterUserId = reporterUserId,
            AssignedOrganizationId = request.IdOrganizacionSugerida,
            IncidentType = dbIncidentType,
            Description = request.Descripcion.Trim(),
            ObservedSpeciesText = NormalizeOptional(request.EspecieObservada),
            EstimatedCount = request.CantidadEstimada,
            ObservedAtUtc = observedAtUtc,
            Department = request.Departamento.Trim(),
            Municipality = request.Municipio.Trim(),
            GeneralZone = request.ZonaGeneral.Trim(),
            ExactAddressReference = NormalizeOptional(request.ReferenciaExacta),
            Latitude = request.Latitud,
            Longitude = request.Longitud,
            ContactPhone = NormalizeOptional(request.TelefonoContacto),
            Status = "received",
            CreatedAtUtc = now
        };

        report.StatusHistory.Add(new ReportStatusHistory
        {
            ChangedByUserId = reporterUserId,
            TargetOrganizationId = report.AssignedOrganizationId,
            PreviousStatus = null,
            NewStatus = "received",
            PublicComment = report.AssignedOrganizationId.HasValue
                ? "Reporte ciudadano recibido con organización sugerida."
                : "Reporte ciudadano recibido.",
            ChangedAtUtc = now
        });

        db.Set<CitizenReport>().Add(report);
        await db.SaveChangesAsync(cancellationToken);

        return await GetOwnAsync(reporterUserId, report.Id, cancellationToken);
    }

    public async Task<PagedResult<ReporteCiudadanoResumenDto>> ListOwnAsync(
        int reporterUserId,
        string? estado,
        string? busqueda,
        PaginationQuery paging,
        CancellationToken cancellationToken = default)
    {
        var query = db.Set<CitizenReport>()
            .AsNoTracking()
            .Where(r => r.ReporterUserId == reporterUserId);

        return await ExecutePagedListAsync(query, estado, busqueda, paging, cancellationToken);
    }

    public async Task<ReporteCiudadanoDetalleDto> GetOwnAsync(
        int reporterUserId,
        int reportId,
        CancellationToken cancellationToken = default)
    {
        var report = await db.Set<CitizenReport>()
            .AsNoTracking()
            .Include(r => r.Evidences)
            .Include(r => r.StatusHistory)
            .FirstOrDefaultAsync(r => r.Id == reportId, cancellationToken)
            ?? throw new NotFoundException("El reporte solicitado no existe.");

        if (report.ReporterUserId != reporterUserId)
        {
            throw new ForbiddenException("No tienes permiso para consultar este reporte.");
        }

        var orgNames = await LoadOrganizationNamesAsync(report, cancellationToken);
        return MapCitizenDetail(report, orgNames);
    }

    public async Task<ReporteCiudadanoDetalleDto> ComplementOwnAsync(
        int reporterUserId,
        int reportId,
        ComplementarReporteRequest request,
        CancellationToken cancellationToken = default)
    {
        var report = await db.Set<CitizenReport>()
            .FirstOrDefaultAsync(r => r.Id == reportId, cancellationToken)
            ?? throw new NotFoundException("El reporte solicitado no existe.");

        if (report.ReporterUserId != reporterUserId)
        {
            throw new ForbiddenException("No tienes permiso para modificar este reporte.");
        }

        if (!CitizenReportStateMachine.CanCitizenComplement(report.Status))
        {
            throw new ConflictException("Solo puedes añadir información mientras el reporte está recibido o requiere información.");
        }

        var now = dateTimeProvider.UtcNow;
        var extra = request.InformacionAdicional.Trim();
        var appended = $"{report.Description}\n\n[Complemento {now:yyyy-MM-dd HH:mm} UTC]: {extra}";
        if (appended.Length > 4000)
        {
            throw new BadRequestException("La descripción total del reporte superaría el máximo de 4000 caracteres.");
        }

        report.Description = appended;
        if (!string.IsNullOrWhiteSpace(request.ReferenciaExacta))
        {
            report.ExactAddressReference = request.ReferenciaExacta.Trim();
        }
        if (!string.IsNullOrWhiteSpace(request.TelefonoContacto))
        {
            report.ContactPhone = request.TelefonoContacto.Trim();
        }

        var previousStatus = report.Status;
        if (report.Status == "needs_info")
        {
            report.Status = "in_review";
        }
        report.UpdatedAtUtc = now;

        db.Set<ReportStatusHistory>().Add(new ReportStatusHistory
        {
            ReportId = report.Id,
            ChangedByUserId = reporterUserId,
            PreviousStatus = previousStatus,
            NewStatus = report.Status,
            PublicComment = $"El ciudadano añadió información complementaria: {Truncate(extra, 850)}",
            ChangedAtUtc = now
        });

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new ConflictException("El reporte cambió mientras se añadía información. Intenta nuevamente.");
        }
        return await GetOwnAsync(reporterUserId, report.Id, cancellationToken);
    }

    public async Task<ReporteCiudadanoDetalleDto> CancelOwnAsync(
        int reporterUserId,
        int reportId,
        CancelarReporteRequest request,
        CancellationToken cancellationToken = default)
    {
        var report = await db.Set<CitizenReport>()
            .FirstOrDefaultAsync(r => r.Id == reportId, cancellationToken)
            ?? throw new NotFoundException("El reporte solicitado no existe.");

        if (report.ReporterUserId != reporterUserId)
        {
            throw new ForbiddenException("No tienes permiso para cancelar este reporte.");
        }

        if (!CitizenReportStateMachine.CanCitizenCancel(report.Status))
        {
            throw new ConflictException("El reporte ya entró en proceso de gestión y no puede ser cancelado.");
        }

        var now = dateTimeProvider.UtcNow;
        var previousStatus = report.Status;
        var motivo = NormalizeOptional(request.Motivo) ?? "Cancelado por el ciudadano autor.";

        report.Status = "cancelled";
        report.PublicResolutionSummary = motivo;
        report.ClosedAtUtc = now;
        report.UpdatedAtUtc = now;

        db.Set<ReportStatusHistory>().Add(new ReportStatusHistory
        {
            ReportId = report.Id,
            ChangedByUserId = reporterUserId,
            PreviousStatus = previousStatus,
            NewStatus = "cancelled",
            PublicComment = motivo,
            ChangedAtUtc = now
        });

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new ConflictException("El reporte cambió mientras se cancelaba. Intenta nuevamente.");
        }
        return await GetOwnAsync(reporterUserId, report.Id, cancellationToken);
    }

    public async Task<EvidenciaReporteDto> UploadEvidenceAsync(
        int reporterUserId,
        int reportId,
        IFormFile file,
        string? caption,
        CancellationToken cancellationToken = default)
    {
        var report = await db.Set<CitizenReport>()
            .FirstOrDefaultAsync(r => r.Id == reportId, cancellationToken)
            ?? throw new NotFoundException("El reporte solicitado no existe.");

        if (report.ReporterUserId != reporterUserId)
        {
            throw new ForbiddenException("Solo el autor del reporte puede adjuntar evidencias.");
        }

        if (CitizenReportStateMachine.IsTerminal(report.Status))
        {
            throw new ConflictException("No se pueden adjuntar evidencias a un reporte cerrado o cancelado.");
        }

        await using var transaction = await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable, cancellationToken);

        var lockedReport = await db.Set<CitizenReport>()
            .Where(r => r.Id == reportId)
            .SingleAsync(cancellationToken);

        if (lockedReport.Status != report.Status)
        {
            throw new ConflictException("El reporte cambió de estado mientras se adjuntaba la evidencia.");
        }

        var currentCount = await db.Set<ReportEvidence>()
            .CountAsync(e => e.ReportId == reportId, cancellationToken);

        if (currentCount >= MaxEvidencesPerReport)
        {
            throw new ConflictException($"Cada reporte admite un máximo de {MaxEvidencesPerReport} fotografías.");
        }

        var stored = await evidenceStorage.SaveImageAsync(file, cancellationToken);
        var now = dateTimeProvider.UtcNow;

        var evidence = new ReportEvidence
        {
            ReportId = reportId,
            UploadedByUserId = reporterUserId,
            StoredFileName = stored.StoredFileName,
            OriginalFileName = stored.OriginalFileName,
            ContentType = stored.ContentType,
            SizeBytes = stored.SizeBytes,
            StorageKey = stored.StorageKey,
            Caption = NormalizeOptional(caption),
            CreatedAtUtc = now
        };

        db.Set<ReportEvidence>().Add(evidence);

        try
        {
            await db.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            await transaction.RollbackAsync(CancellationToken.None);
            await evidenceStorage.DeleteIfExistsAsync(stored.StorageKey, CancellationToken.None);
            throw new ConflictException("El reporte cambió mientras se adjuntaba la evidencia. Intenta nuevamente.");
        }
        catch
        {
            await transaction.RollbackAsync(CancellationToken.None);
            await evidenceStorage.DeleteIfExistsAsync(stored.StorageKey, CancellationToken.None);
            throw;
        }

        return MapEvidence(evidence);
    }

    public async Task<EvidenceFileDownload> OpenEvidenceFileAsync(
        int requesterUserId,
        int reportId,
        int evidenceId,
        int? scopedOrganizationId,
        CancellationToken cancellationToken = default)
    {
        var report = await db.Set<CitizenReport>()
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == reportId, cancellationToken)
            ?? throw new NotFoundException("El reporte solicitado no existe.");

        if (scopedOrganizationId.HasValue && report.AssignedOrganizationId != scopedOrganizationId.Value)
        {
            throw new NotFoundException("El reporte no pertenece a la organización solicitada.");
        }

        var hasAccess = report.ReporterUserId == requesterUserId
            || currentUser.IsInGlobalRole(Roles.PlatformAdmin)
            || (report.AssignedOrganizationId.HasValue
                && await organizationAccess.HasOrganizationAccessAsync(
                    requesterUserId,
                    report.AssignedOrganizationId.Value,
                    Roles.OrganizationalRoles,
                    cancellationToken));

        if (!hasAccess)
        {
            throw new ForbiddenException("No tienes permiso para acceder a las evidencias de este reporte.");
        }

        var evidence = await db.Set<ReportEvidence>()
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == evidenceId && e.ReportId == reportId, cancellationToken)
            ?? throw new NotFoundException("La evidencia solicitada no existe.");

        var stream = await evidenceStorage.OpenReadAsync(evidence.StorageKey, cancellationToken);
        return new EvidenceFileDownload(stream, evidence.ContentType, evidence.OriginalFileName);
    }

    public async Task<PagedResult<ReporteCiudadanoResumenDto>> ListByOrganizationAsync(
        int organizationId,
        string? estado,
        string? busqueda,
        PaginationQuery paging,
        CancellationToken cancellationToken = default)
    {
        var query = db.Set<CitizenReport>()
            .AsNoTracking()
            .Where(r => r.AssignedOrganizationId == organizationId);

        return await ExecutePagedListAsync(query, estado, busqueda, paging, cancellationToken);
    }

    public async Task<PagedResult<ReporteCiudadanoResumenDto>> ListAllForAdminAsync(
        string? estado,
        int? idOrganizacion,
        string? busqueda,
        PaginationQuery paging,
        CancellationToken cancellationToken = default)
    {
        var query = db.Set<CitizenReport>().AsNoTracking();
        if (idOrganizacion.HasValue)
        {
            query = query.Where(r => r.AssignedOrganizationId == idOrganizacion.Value);
        }

        return await ExecutePagedListAsync(query, estado, busqueda, paging, cancellationToken);
    }

    public async Task<ReporteOrganizacionDetalleDto> GetForReviewAsync(
        int reportId,
        int? scopedOrganizationId,
        CancellationToken cancellationToken = default)
    {
        var report = await db.Set<CitizenReport>()
            .AsNoTracking()
            .Include(r => r.Evidences)
            .Include(r => r.StatusHistory)
            .FirstOrDefaultAsync(r => r.Id == reportId, cancellationToken)
            ?? throw new NotFoundException("El reporte solicitado no existe.");

        if (scopedOrganizationId.HasValue && report.AssignedOrganizationId != scopedOrganizationId.Value)
        {
            throw new NotFoundException("El reporte no pertenece a la organización solicitada.");
        }

        var orgNames = await LoadOrganizationNamesAsync(report, cancellationToken);
        var userIds = report.StatusHistory.Select(h => h.ChangedByUserId)
            .Append(report.ReporterUserId)
            .Distinct()
            .ToList();

        var users = await db.Users
            .AsNoTracking()
            .Where(u => userIds.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, cancellationToken);

        var reporter = users.GetValueOrDefault(report.ReporterUserId);

        return new ReporteOrganizacionDetalleDto(
            IdReporte: report.Id,
            CodigoSeguimiento: report.TrackingCode,
            IdCiudadano: report.ReporterUserId,
            NombreCiudadano: reporter?.FullName ?? "Usuario",
            CorreoCiudadano: reporter?.Email ?? string.Empty,
            TelefonoContacto: report.ContactPhone,
            IdOrganizacionAsignada: report.AssignedOrganizationId,
            NombreOrganizacionAsignada: report.AssignedOrganizationId.HasValue
                ? orgNames.GetValueOrDefault(report.AssignedOrganizationId.Value)
                : null,
            TipoIncidente: CitizenContractValues.IncidentTypes.ToContract(report.IncidentType),
            Descripcion: report.Description,
            EspecieObservada: report.ObservedSpeciesText,
            CantidadEstimada: report.EstimatedCount,
            FechaObservacionUtc: report.ObservedAtUtc,
            Departamento: report.Department,
            Municipio: report.Municipality,
            ZonaGeneral: report.GeneralZone,
            ReferenciaExacta: report.ExactAddressReference,
            Latitud: report.Latitude,
            Longitud: report.Longitude,
            Estado: CitizenContractValues.ReportStatuses.ToContract(report.Status),
            ResumenResolucionPublica: report.PublicResolutionSummary,
            FechaReporteUtc: report.CreatedAtUtc,
            FechaRevisionUtc: report.ReviewedAtUtc,
            FechaCierreUtc: report.ClosedAtUtc,
            Evidencias: report.Evidences.OrderBy(e => e.Id).Select(MapEvidence).ToList(),
            Historial: report.StatusHistory
                .OrderBy(h => h.ChangedAtUtc)
                .ThenBy(h => h.Id)
                .Select(h => new HistorialReporteInternoDto(
                    h.Id,
                    h.ChangedByUserId,
                    users.GetValueOrDefault(h.ChangedByUserId)?.FullName,
                    h.PreviousStatus is null ? null : CitizenContractValues.ReportStatuses.ToContract(h.PreviousStatus),
                    CitizenContractValues.ReportStatuses.ToContract(h.NewStatus),
                    h.TargetOrganizationId,
                    h.TargetOrganizationId.HasValue ? orgNames.GetValueOrDefault(h.TargetOrganizationId.Value) : null,
                    h.PublicComment,
                    h.InternalComment,
                    h.ChangedAtUtc))
                .ToList());
    }

    public async Task<ReporteOrganizacionDetalleDto> TransitionAsync(
        int actorUserId,
        int reportId,
        int? scopedOrganizationId,
        CambiarEstadoReporteRequest request,
        CancellationToken cancellationToken = default)
    {
        var targetDbStatus = CitizenContractValues.ReportStatuses.ToDatabase(request.NuevoEstado)
            ?? throw new BadRequestException("El estado destino especificado no es válido.");

        if (targetDbStatus == "linked")
        {
            throw new BadRequestException("El estado 'vinculado' solo puede asignarse mediante la integración con Gestión de Animales.");
        }

        if (targetDbStatus == "cancelled")
        {
            throw new BadRequestException("Solo el ciudadano autor puede cancelar un reporte.");
        }

        if (targetDbStatus == "derived")
        {
            throw new BadRequestException("Para derivar o asignar un reporte a una organización usa el endpoint de asignación/derivación.");
        }

        var report = await db.Set<CitizenReport>()
            .FirstOrDefaultAsync(r => r.Id == reportId, cancellationToken)
            ?? throw new NotFoundException("El reporte solicitado no existe.");

        if (scopedOrganizationId.HasValue && report.AssignedOrganizationId != scopedOrganizationId.Value)
        {
            throw new NotFoundException("El reporte no pertenece a la organización solicitada.");
        }

        if (!CitizenReportStateMachine.CanReviewTransition(report.Status, targetDbStatus))
        {
            var currentContract = CitizenContractValues.ReportStatuses.ToContract(report.Status);
            throw new ConflictException($"No se puede cambiar un reporte desde '{currentContract}' hacia '{request.NuevoEstado.Trim()}'.");
        }

        var publicComment = NormalizeOptional(request.ComentarioPublico);
        if (targetDbStatus is "rejected" or "needs_info" && string.IsNullOrWhiteSpace(publicComment))
        {
            throw new BadRequestException("Debes indicar un comentario público explicando el motivo o la información requerida.");
        }

        var now = dateTimeProvider.UtcNow;
        var previousStatus = report.Status;
        report.Status = targetDbStatus;
        report.ReviewerUserId = actorUserId;
        report.ReviewedAtUtc ??= now;
        report.UpdatedAtUtc = now;

        if (targetDbStatus is "resolved" or "rejected")
        {
            report.ClosedAtUtc = now;
            if (!string.IsNullOrWhiteSpace(publicComment))
            {
                report.PublicResolutionSummary = publicComment;
            }
        }

        db.Set<ReportStatusHistory>().Add(new ReportStatusHistory
        {
            ReportId = report.Id,
            ChangedByUserId = actorUserId,
            PreviousStatus = previousStatus,
            NewStatus = targetDbStatus,
            PublicComment = publicComment,
            InternalComment = NormalizeOptional(request.ComentarioInterno),
            ChangedAtUtc = now
        });

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new ConflictException("El reporte cambió mientras se actualizaba su estado. Intenta nuevamente.");
        }
        return await GetForReviewAsync(report.Id, scopedOrganizationId, cancellationToken);
    }

    public Task<ReporteOrganizacionDetalleDto> AssignAsync(
        int adminUserId,
        int reportId,
        AsignarReporteRequest request,
        CancellationToken cancellationToken = default) =>
        AssignOrDeriveInternalAsync(adminUserId, scopedOrganizationId: null, reportId, request, cancellationToken);

    public Task<ReporteOrganizacionDetalleDto> DeriveAsync(
        int actorUserId,
        int sourceOrganizationId,
        int reportId,
        AsignarReporteRequest request,
        CancellationToken cancellationToken = default) =>
        AssignOrDeriveInternalAsync(actorUserId, sourceOrganizationId, reportId, request, cancellationToken);

    public async Task MarkReportLinkedAsync(
        int reportId,
        int organizationId,
        int reviewerUserId,
        string? publicComment = null,
        CancellationToken cancellationToken = default)
    {
        var report = await db.Set<CitizenReport>()
            .FirstOrDefaultAsync(r => r.Id == reportId, cancellationToken)
            ?? throw new NotFoundException("El reporte solicitado no existe.");

        if (report.AssignedOrganizationId != organizationId)
        {
            throw new ForbiddenException("El reporte no está asignado a la organización indicada.");
        }

        if (report.Status is not ("accepted" or "derived"))
        {
            throw new ConflictException("El reporte no se encuentra en un estado válido para vincularse a un animal.");
        }

        var now = dateTimeProvider.UtcNow;
        var previousStatus = report.Status;
        report.Status = "linked";
        report.ReviewerUserId = reviewerUserId;
        report.ReviewedAtUtc ??= now;
        report.UpdatedAtUtc = now;

        db.Set<ReportStatusHistory>().Add(new ReportStatusHistory
        {
            ReportId = report.Id,
            ChangedByUserId = reviewerUserId,
            TargetOrganizationId = organizationId,
            PreviousStatus = previousStatus,
            NewStatus = "linked",
            PublicComment = NormalizeOptional(publicComment) ?? "El caso fue aceptado e integrado al registro oficial de animales de la organización.",
            ChangedAtUtc = now
        });

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new ConflictException("El reporte cambió mientras se vinculaba con el registro animal. Intenta nuevamente.");
        }
    }

    private async Task<ReporteOrganizacionDetalleDto> AssignOrDeriveInternalAsync(
        int actorUserId,
        int? scopedOrganizationId,
        int reportId,
        AsignarReporteRequest request,
        CancellationToken cancellationToken)
    {
        var targetOrg = await EnsureApprovedOrganizationAsync(request.IdOrganizacionDestino, cancellationToken);

        var report = await db.Set<CitizenReport>()
            .FirstOrDefaultAsync(r => r.Id == reportId, cancellationToken)
            ?? throw new NotFoundException("El reporte solicitado no existe.");

        if (scopedOrganizationId.HasValue && report.AssignedOrganizationId != scopedOrganizationId.Value)
        {
            throw new NotFoundException("El reporte no pertenece a la organización solicitada.");
        }

        if (!CitizenReportStateMachine.CanAssignOrDerive(report.Status))
        {
            throw new ConflictException("No se puede asignar o derivar un reporte en su estado actual.");
        }

        if (report.AssignedOrganizationId == targetOrg.Id && report.Status == "derived")
        {
            throw new ConflictException("El reporte ya se encuentra derivado a la organización indicada.");
        }

        var now = dateTimeProvider.UtcNow;
        var previousStatus = report.Status;
        report.AssignedOrganizationId = targetOrg.Id;
        report.Status = "derived";
        report.ReviewerUserId = actorUserId;
        report.ReviewedAtUtc ??= now;
        report.UpdatedAtUtc = now;

        var defaultPublic = scopedOrganizationId.HasValue
            ? $"Reporte derivado a {targetOrg.Name}."
            : $"Reporte asignado a {targetOrg.Name}.";

        db.Set<ReportStatusHistory>().Add(new ReportStatusHistory
        {
            ReportId = report.Id,
            ChangedByUserId = actorUserId,
            TargetOrganizationId = targetOrg.Id,
            PreviousStatus = previousStatus,
            NewStatus = "derived",
            PublicComment = NormalizeOptional(request.ComentarioPublico) ?? defaultPublic,
            InternalComment = NormalizeOptional(request.ComentarioInterno),
            ChangedAtUtc = now
        });

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new ConflictException("El reporte cambió mientras se asignaba o derivaba. Intenta nuevamente.");
        }

        // If derived out of sourceOrganizationId, query without scoped org filter to return the updated state.
        return await GetForReviewAsync(report.Id, scopedOrganizationId: null, cancellationToken);
    }

    private async Task<Organization> EnsureApprovedOrganizationAsync(int organizationId, CancellationToken cancellationToken)
    {
        var org = await db.Organizations
            .AsNoTracking()
            .FirstOrDefaultAsync(o => o.Id == organizationId && o.IsActive && o.ReviewStatus == "aprobada", cancellationToken);

        return org ?? throw new BadRequestException(
            $"La organización {organizationId} no existe, está inactiva o aún no ha sido aprobada.");
    }

    private async Task<PagedResult<ReporteCiudadanoResumenDto>> ExecutePagedListAsync(
        IQueryable<CitizenReport> baseQuery,
        string? estado,
        string? busqueda,
        PaginationQuery paging,
        CancellationToken cancellationToken)
    {
        if (!string.IsNullOrWhiteSpace(estado))
        {
            var dbStatus = CitizenContractValues.ReportStatuses.ToDatabase(estado)
                ?? throw new BadRequestException("El filtro de estado no es válido.");
            baseQuery = baseQuery.Where(r => r.Status == dbStatus);
        }

        if (!string.IsNullOrWhiteSpace(busqueda))
        {
            var term = busqueda.Trim();
            baseQuery = baseQuery.Where(r =>
                r.GeneralZone.Contains(term) ||
                r.Municipality.Contains(term) ||
                r.Department.Contains(term) ||
                (r.ObservedSpeciesText != null && r.ObservedSpeciesText.Contains(term)) ||
                r.Description.Contains(term));
        }

        var total = await baseQuery.CountAsync(cancellationToken);

        var rows = await baseQuery
            .OrderByDescending(r => r.CreatedAtUtc)
            .ThenByDescending(r => r.Id)
            .Skip(paging.Skip)
            .Take(paging.NormalizedPageSize)
            .Select(r => new
            {
                Report = r,
                EvidenceCount = r.Evidences.Count,
                OrgName = r.AssignedOrganizationId.HasValue
                    ? db.Organizations
                        .Where(o => o.Id == r.AssignedOrganizationId.Value)
                        .Select(o => o.Name)
                        .FirstOrDefault()
                    : null
            })
            .ToListAsync(cancellationToken);

        var items = rows.Select(x => new ReporteCiudadanoResumenDto(
            IdReporte: x.Report.Id,
            CodigoSeguimiento: x.Report.TrackingCode,
            IdOrganizacionAsignada: x.Report.AssignedOrganizationId,
            NombreOrganizacionAsignada: x.OrgName,
            TipoIncidente: CitizenContractValues.IncidentTypes.ToContract(x.Report.IncidentType),
            EspecieObservada: x.Report.ObservedSpeciesText,
            CantidadEstimada: x.Report.EstimatedCount,
            Departamento: x.Report.Department,
            Municipio: x.Report.Municipality,
            ZonaGeneral: x.Report.GeneralZone,
            Estado: CitizenContractValues.ReportStatuses.ToContract(x.Report.Status),
            CantidadEvidencias: x.EvidenceCount,
            FechaObservacionUtc: x.Report.ObservedAtUtc,
            FechaReporteUtc: x.Report.CreatedAtUtc,
            FechaRevisionUtc: x.Report.ReviewedAtUtc)).ToList();

        return PagedResult<ReporteCiudadanoResumenDto>.Create(
            items,
            total,
            paging.NormalizedPage,
            paging.NormalizedPageSize);
    }

    private async Task<Dictionary<int, string>> LoadOrganizationNamesAsync(
        CitizenReport report,
        CancellationToken cancellationToken)
    {
        var ids = report.StatusHistory
            .Where(h => h.TargetOrganizationId.HasValue)
            .Select(h => h.TargetOrganizationId!.Value)
            .ToList();

        if (report.AssignedOrganizationId.HasValue)
        {
            ids.Add(report.AssignedOrganizationId.Value);
        }

        if (ids.Count == 0)
        {
            return [];
        }

        var distinctIds = ids.Distinct().ToList();
        return await db.Organizations
            .AsNoTracking()
            .Where(o => distinctIds.Contains(o.Id))
            .ToDictionaryAsync(o => o.Id, o => o.Name, cancellationToken);
    }

    private static ReporteCiudadanoDetalleDto MapCitizenDetail(
        CitizenReport report,
        IReadOnlyDictionary<int, string> orgNames) =>
        new(
            IdReporte: report.Id,
            CodigoSeguimiento: report.TrackingCode,
            IdOrganizacionAsignada: report.AssignedOrganizationId,
            NombreOrganizacionAsignada: report.AssignedOrganizationId.HasValue
                ? orgNames.GetValueOrDefault(report.AssignedOrganizationId.Value)
                : null,
            TipoIncidente: CitizenContractValues.IncidentTypes.ToContract(report.IncidentType),
            Descripcion: report.Description,
            EspecieObservada: report.ObservedSpeciesText,
            CantidadEstimada: report.EstimatedCount,
            FechaObservacionUtc: report.ObservedAtUtc,
            Departamento: report.Department,
            Municipio: report.Municipality,
            ZonaGeneral: report.GeneralZone,
            ReferenciaExacta: report.ExactAddressReference,
            Latitud: report.Latitude,
            Longitud: report.Longitude,
            TelefonoContacto: report.ContactPhone,
            Estado: CitizenContractValues.ReportStatuses.ToContract(report.Status),
            ResumenResolucionPublica: report.PublicResolutionSummary,
            FechaReporteUtc: report.CreatedAtUtc,
            FechaRevisionUtc: report.ReviewedAtUtc,
            FechaCierreUtc: report.ClosedAtUtc,
            Evidencias: report.Evidences.OrderBy(e => e.Id).Select(MapEvidence).ToList(),
            Historial: report.StatusHistory
                .OrderBy(h => h.ChangedAtUtc)
                .ThenBy(h => h.Id)
                .Select(h => new HistorialReportePublicoDto(
                    h.Id,
                    h.PreviousStatus is null ? null : CitizenContractValues.ReportStatuses.ToContract(h.PreviousStatus),
                    CitizenContractValues.ReportStatuses.ToContract(h.NewStatus),
                    h.TargetOrganizationId,
                    h.TargetOrganizationId.HasValue ? orgNames.GetValueOrDefault(h.TargetOrganizationId.Value) : null,
                    h.PublicComment,
                    h.ChangedAtUtc))
                .ToList());

    private static EvidenciaReporteDto MapEvidence(ReportEvidence e) =>
        new(e.Id, e.ReportId, e.OriginalFileName, e.ContentType, e.SizeBytes, e.Caption, e.CreatedAtUtc);

    private static DateTime NormalizeUtc(DateTime value) =>
        value.Kind switch
        {
            DateTimeKind.Utc => value,
            DateTimeKind.Local => value.ToUniversalTime(),
            _ => DateTime.SpecifyKind(value, DateTimeKind.Utc)
        };

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static string Truncate(string value, int maxLength) =>
        value.Length <= maxLength ? value : $"{value[..(maxLength - 1)]}…";
}
