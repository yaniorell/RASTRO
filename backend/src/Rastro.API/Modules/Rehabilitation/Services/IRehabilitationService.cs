using Rastro.API.Modules.Rehabilitation.DTOs;
using Rastro.API.Shared.Responses;

namespace Rastro.API.Modules.Rehabilitation.Services;

public interface IRehabilitationService
{
    Task<PagedResult<RehabilitationProcessResponse>> ListProcessesAsync(
        int organizationId,
        PaginationQuery pagination,
        string? search,
        CancellationToken cancellationToken = default);

    Task<RehabilitationProcessResponse> GetProcessAsync(
        int organizationId,
        int id,
        CancellationToken cancellationToken = default);

    Task<RehabilitationProcessResponse> CreateProcessAsync(
        int organizationId,
        CreateRehabilitationProcessRequest request,
        CancellationToken cancellationToken = default);

    Task<PagedResult<FinalDestinationResponse>> ListDestinationsAsync(
        int organizationId,
        PaginationQuery pagination,
        CancellationToken cancellationToken = default);

    Task<FinalDestinationResponse> GetDestinationAsync(
        int organizationId,
        int id,
        CancellationToken cancellationToken = default);

    Task<FinalDestinationResponse> CreateDestinationAsync(
        int organizationId,
        CreateFinalDestinationRequest request,
        CancellationToken cancellationToken = default);
}
