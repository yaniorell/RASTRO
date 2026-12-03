using Rastro.API.Modules.Citizens.DTOs;
using Rastro.API.Shared.Responses;

namespace Rastro.API.Modules.Citizens.Services;

public interface IParticipationService
{
    Task<SolicitudParticipacionDto> CreateAsync(
        int citizenUserId,
        CrearSolicitudParticipacionRequest request,
        CancellationToken cancellationToken = default);

    Task<PagedResult<SolicitudParticipacionDto>> ListOwnAsync(
        int citizenUserId,
        string? estado,
        PaginationQuery paging,
        CancellationToken cancellationToken = default);

    Task<SolicitudParticipacionDto> CancelOwnAsync(
        int citizenUserId,
        int requestId,
        CancellationToken cancellationToken = default);

    Task<PagedResult<SolicitudParticipacionDto>> ListByOrganizationAsync(
        int organizationId,
        string? estado,
        PaginationQuery paging,
        CancellationToken cancellationToken = default);

    Task<SolicitudParticipacionDto> ResolveAsync(
        int reviewerUserId,
        int organizationId,
        int requestId,
        ResolverSolicitudParticipacionRequest request,
        CancellationToken cancellationToken = default);
}
