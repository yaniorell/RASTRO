using Microsoft.EntityFrameworkCore;
using Rastro.API.Infrastructure.Persistence;
using Rastro.API.Modules.Citizens.DTOs;
using Rastro.API.Modules.Citizens.Entities;
using Rastro.API.Modules.Organizations.Services;
using Rastro.API.Shared.Exceptions;
using Rastro.API.Shared.Interfaces;
using Rastro.API.Shared.Responses;

namespace Rastro.API.Modules.Citizens.Services;

public sealed class ParticipationService(
    AppDbContext db,
    IOrganizationsService organizationsService,
    IDateTimeProvider dateTimeProvider) : IParticipationService
{
    public async Task<SolicitudParticipacionDto> CreateAsync(
        int citizenUserId,
        CrearSolicitudParticipacionRequest request,
        CancellationToken cancellationToken = default)
    {
        var organization = await organizationsService.GetPublicAsync(request.IdOrganizacion, cancellationToken)
            ?? throw new BadRequestException("La organización seleccionada no existe o no está disponible públicamente.");

        var dbRefType = CitizenContractValues.ParticipationReferenceTypes.ToDatabase(request.TipoReferencia)
            ?? throw new BadRequestException("El tipo de referencia debe ser 'general', 'campana' o 'necesidad'.");

        string referenceKey;
        string? referenceTitle = null;

        if (dbRefType == "general")
        {
            if (request.IdReferencia.HasValue)
            {
                throw new BadRequestException("Las solicitudes de tipo 'general' no deben especificar idReferencia.");
            }
            referenceKey = "general";
        }
        else if (dbRefType == "campaign")
        {
            if (!request.IdReferencia.HasValue || request.IdReferencia.Value < 1)
            {
                throw new BadRequestException("Debes indicar un idReferencia válido para postular a una campaña.");
            }

            var campaigns = await organizationsService.ListActiveCampaignsAsync(organization.IdOrganizacion, cancellationToken);
            var campaign = campaigns.FirstOrDefault(c => c.IdCampana == request.IdReferencia.Value)
                ?? throw new BadRequestException("La campaña indicada no pertenece a la organización o no está activa.");

            referenceKey = $"campaign:{campaign.IdCampana}";
            referenceTitle = campaign.Titulo;
        }
        else
        {
            if (!request.IdReferencia.HasValue || request.IdReferencia.Value < 1)
            {
                throw new BadRequestException("Debes indicar un idReferencia válido para postular a una necesidad.");
            }

            var needs = await organizationsService.ListOpenNeedsAsync(organization.IdOrganizacion, cancellationToken);
            var need = needs.FirstOrDefault(n => n.IdNecesidad == request.IdReferencia.Value)
                ?? throw new BadRequestException("La necesidad indicada no pertenece a la organización o ya fue cubierta.");

            referenceKey = $"need:{need.IdNecesidad}";
            referenceTitle = need.Descripcion.Length <= 200 ? need.Descripcion : need.Descripcion[..200];
        }

        var duplicateActive = await db.Set<ParticipationRequest>()
            .AsNoTracking()
            .AnyAsync(
                r => r.CitizenUserId == citizenUserId
                     && r.OrganizationId == organization.IdOrganizacion
                     && r.ReferenceKey == referenceKey
                     && (r.Status == "pending" || r.Status == "in_review"),
                cancellationToken);

        if (duplicateActive)
        {
            throw new ConflictException("Ya tienes una solicitud activa para esta oportunidad en esa organización.");
        }

        var now = dateTimeProvider.UtcNow;
        var entity = new ParticipationRequest
        {
            CitizenUserId = citizenUserId,
            OrganizationId = organization.IdOrganizacion,
            ReferenceType = dbRefType,
            ReferenceId = request.IdReferencia,
            ReferenceKey = referenceKey,
            ReferenceTitleSnapshot = referenceTitle,
            InterestArea = request.AreaInteres.Trim(),
            Message = request.Mensaje.Trim(),
            Availability = NormalizeOptional(request.Disponibilidad),
            Status = "pending",
            CreatedAtUtc = now
        };

        db.Set<ParticipationRequest>().Add(entity);
        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            throw new ConflictException("No se pudo crear la solicitud porque ya existe una solicitud activa o ocurrió un conflicto de datos.");
        }

        var citizenName = await db.Users
            .AsNoTracking()
            .Where(u => u.Id == citizenUserId)
            .Select(u => u.FullName)
            .FirstOrDefaultAsync(cancellationToken);

        return MapDto(entity, citizenName, organization.Nombre);
    }

    public async Task<PagedResult<SolicitudParticipacionDto>> ListOwnAsync(
        int citizenUserId,
        string? estado,
        PaginationQuery paging,
        CancellationToken cancellationToken = default)
    {
        var query = db.Set<ParticipationRequest>()
            .AsNoTracking()
            .Where(r => r.CitizenUserId == citizenUserId);

        return await ExecutePagedListAsync(query, estado, paging, cancellationToken);
    }

    public async Task<SolicitudParticipacionDto> CancelOwnAsync(
        int citizenUserId,
        int requestId,
        CancellationToken cancellationToken = default)
    {
        var entity = await db.Set<ParticipationRequest>()
            .FirstOrDefaultAsync(r => r.Id == requestId, cancellationToken)
            ?? throw new NotFoundException("La solicitud de participación no existe.");

        if (entity.CitizenUserId != citizenUserId)
        {
            throw new ForbiddenException("No tienes permiso para cancelar esta solicitud.");
        }

        if (entity.Status is not ("pending" or "in_review"))
        {
            throw new ConflictException("Solo puedes cancelar solicitudes pendientes o en revisión.");
        }

        var now = dateTimeProvider.UtcNow;
        entity.Status = "cancelled";
        entity.UpdatedAtUtc = now;

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new ConflictException("La solicitud cambió mientras se cancelaba. Intenta nuevamente.");
        }
        return await LoadSingleDtoAsync(entity, cancellationToken);
    }

    public async Task<PagedResult<SolicitudParticipacionDto>> ListByOrganizationAsync(
        int organizationId,
        string? estado,
        PaginationQuery paging,
        CancellationToken cancellationToken = default)
    {
        var query = db.Set<ParticipationRequest>()
            .AsNoTracking()
            .Where(r => r.OrganizationId == organizationId);

        return await ExecutePagedListAsync(query, estado, paging, cancellationToken);
    }

    public async Task<SolicitudParticipacionDto> ResolveAsync(
        int reviewerUserId,
        int organizationId,
        int requestId,
        ResolverSolicitudParticipacionRequest request,
        CancellationToken cancellationToken = default)
    {
        var entity = await db.Set<ParticipationRequest>()
            .FirstOrDefaultAsync(r => r.Id == requestId && r.OrganizationId == organizationId, cancellationToken)
            ?? throw new NotFoundException("La solicitud de participación no existe en esta organización.");

        if (entity.Status is not ("pending" or "in_review"))
        {
            throw new ConflictException("La solicitud ya fue resuelta o cancelada.");
        }

        var targetDbStatus = CitizenContractValues.ParticipationStatuses.ToDatabase(request.Estado)
            ?? throw new BadRequestException("El estado especificado no es válido.");

        if (targetDbStatus is not ("in_review" or "approved" or "rejected"))
        {
            throw new BadRequestException("Solo puedes cambiar la solicitud a 'en_revision', 'aprobada' o 'rechazada'.");
        }

        if (targetDbStatus == "rejected" && string.IsNullOrWhiteSpace(request.RespuestaOrganizacion))
        {
            throw new BadRequestException("Debes indicar una respuesta al rechazar una solicitud.");
        }

        var now = dateTimeProvider.UtcNow;
        entity.Status = targetDbStatus;
        entity.OrganizationResponse = NormalizeOptional(request.RespuestaOrganizacion);
        entity.ReviewedByUserId = reviewerUserId;
        entity.ReviewedAtUtc = now;
        entity.UpdatedAtUtc = now;

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new ConflictException("La solicitud cambió mientras se revisaba. Intenta nuevamente.");
        }
        return await LoadSingleDtoAsync(entity, cancellationToken);
    }

    private async Task<PagedResult<SolicitudParticipacionDto>> ExecutePagedListAsync(
        IQueryable<ParticipationRequest> query,
        string? estado,
        PaginationQuery paging,
        CancellationToken cancellationToken)
    {
        if (!string.IsNullOrWhiteSpace(estado))
        {
            var dbStatus = CitizenContractValues.ParticipationStatuses.ToDatabase(estado)
                ?? throw new BadRequestException("El filtro de estado no es válido.");
            query = query.Where(r => r.Status == dbStatus);
        }

        var total = await query.CountAsync(cancellationToken);

        var rows = await query
            .OrderByDescending(r => r.CreatedAtUtc)
            .ThenByDescending(r => r.Id)
            .Skip(paging.Skip)
            .Take(paging.NormalizedPageSize)
            .Select(r => new
            {
                Request = r,
                CitizenName = db.Users
                    .Where(u => u.Id == r.CitizenUserId)
                    .Select(u => u.FullName)
                    .FirstOrDefault(),
                OrgName = db.Organizations
                    .Where(o => o.Id == r.OrganizationId)
                    .Select(o => o.Name)
                    .FirstOrDefault() ?? string.Empty
            })
            .ToListAsync(cancellationToken);

        var items = rows.Select(x => MapDto(x.Request, x.CitizenName, x.OrgName)).ToList();

        return PagedResult<SolicitudParticipacionDto>.Create(
            items,
            total,
            paging.NormalizedPage,
            paging.NormalizedPageSize);
    }

    private async Task<SolicitudParticipacionDto> LoadSingleDtoAsync(
        ParticipationRequest entity,
        CancellationToken cancellationToken)
    {
        var citizenName = await db.Users
            .AsNoTracking()
            .Where(u => u.Id == entity.CitizenUserId)
            .Select(u => u.FullName)
            .FirstOrDefaultAsync(cancellationToken);

        var orgName = await db.Organizations
            .AsNoTracking()
            .Where(o => o.Id == entity.OrganizationId)
            .Select(o => o.Name)
            .FirstOrDefaultAsync(cancellationToken) ?? string.Empty;

        return MapDto(entity, citizenName, orgName);
    }

    private static SolicitudParticipacionDto MapDto(
        ParticipationRequest entity,
        string? citizenName,
        string orgName) =>
        new(
            IdSolicitud: entity.Id,
            IdCiudadano: entity.CitizenUserId,
            NombreCiudadano: citizenName,
            IdOrganizacion: entity.OrganizationId,
            NombreOrganizacion: orgName,
            TipoReferencia: CitizenContractValues.ParticipationReferenceTypes.ToContract(entity.ReferenceType),
            IdReferencia: entity.ReferenceId,
            TituloReferencia: entity.ReferenceTitleSnapshot,
            AreaInteres: entity.InterestArea,
            Mensaje: entity.Message,
            Disponibilidad: entity.Availability,
            Estado: CitizenContractValues.ParticipationStatuses.ToContract(entity.Status),
            RespuestaOrganizacion: entity.OrganizationResponse,
            FechaCreacionUtc: entity.CreatedAtUtc,
            FechaRevisionUtc: entity.ReviewedAtUtc);

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
