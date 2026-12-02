using Microsoft.EntityFrameworkCore;
using Rastro.API.Infrastructure.Persistence;
using Rastro.API.Modules.Rehabilitation.DTOs;
using Rastro.API.Modules.Rehabilitation.Entities;
using Rastro.API.Shared.Exceptions;
using Rastro.API.Shared.Responses;

namespace Rastro.API.Modules.Rehabilitation.Services;

public sealed class RehabilitationService(AppDbContext dbContext) : IRehabilitationService
{
    public async Task<PagedResult<RehabilitationProcessResponse>> ListProcessesAsync(
        int organizationId,
        PaginationQuery pagination,
        string? search,
        CancellationToken cancellationToken = default)
    {
        var query = dbContext.Set<RehabilitationProcess>()
            .AsNoTracking()
            .Where(process => process.OrganizationId == organizationId);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var searchTerm = search.Trim();
            query = query.Where(process =>
                process.AnimalName.Contains(searchTerm) ||
                process.Species.Contains(searchTerm) ||
                process.Responsible.Contains(searchTerm));
        }

        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(process => process.Id)
            .Skip(pagination.Skip)
            .Take(pagination.NormalizedPageSize)
            .Select(process => ToResponse(process))
            .ToListAsync(cancellationToken);

        return PagedResult<RehabilitationProcessResponse>.Create(
            items,
            total,
            pagination.NormalizedPage,
            pagination.NormalizedPageSize);
    }

    public async Task<RehabilitationProcessResponse> GetProcessAsync(
        int organizationId,
        int id,
        CancellationToken cancellationToken = default)
    {
        var process = await dbContext.Set<RehabilitationProcess>()
            .AsNoTracking()
            .FirstOrDefaultAsync(
                item => item.Id == id && item.OrganizationId == organizationId,
                cancellationToken)
            ?? throw new NotFoundException($"No existe el proceso de rehabilitación {id} en esta organización.");

        return ToResponse(process);
    }

    public async Task<RehabilitationProcessResponse> CreateProcessAsync(
        int organizationId,
        CreateRehabilitationProcessRequest request,
        CancellationToken cancellationToken = default)
    {
        var process = new RehabilitationProcess
        {
            OrganizationId = organizationId,
            AnimalId = request.IdAnimal,
            AnimalName = request.NombreAnimal.Trim(),
            Species = request.Especie.Trim(),
            Stage = request.Estado,
            Status = request.EstadoProceso,
            EntryDate = request.FechaIngreso!.Value,
            Responsible = request.Responsable.Trim(),
            Progress = request.Progreso,
            NextReviewDate = request.ProximaRevision!.Value,
            Observation = request.Observacion.Trim()
        };

        dbContext.Set<RehabilitationProcess>().Add(process);
        await dbContext.SaveChangesAsync(cancellationToken);
        return ToResponse(process);
    }

    public async Task<PagedResult<FinalDestinationResponse>> ListDestinationsAsync(
        int organizationId,
        PaginationQuery pagination,
        CancellationToken cancellationToken = default)
    {
        var query = dbContext.Set<FinalDestination>()
            .AsNoTracking()
            .Where(destination => destination.OrganizationId == organizationId);

        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(destination => destination.Id)
            .Skip(pagination.Skip)
            .Take(pagination.NormalizedPageSize)
            .Select(destination => ToResponse(destination))
            .ToListAsync(cancellationToken);

        return PagedResult<FinalDestinationResponse>.Create(
            items,
            total,
            pagination.NormalizedPage,
            pagination.NormalizedPageSize);
    }

    public async Task<FinalDestinationResponse> GetDestinationAsync(
        int organizationId,
        int id,
        CancellationToken cancellationToken = default)
    {
        var destination = await dbContext.Set<FinalDestination>()
            .AsNoTracking()
            .FirstOrDefaultAsync(
                item => item.Id == id && item.OrganizationId == organizationId,
                cancellationToken)
            ?? throw new NotFoundException($"No existe el destino final {id} en esta organización.");

        return ToResponse(destination);
    }

    public async Task<FinalDestinationResponse> CreateDestinationAsync(
        int organizationId,
        CreateFinalDestinationRequest request,
        CancellationToken cancellationToken = default)
    {
        var destination = new FinalDestination
        {
            OrganizationId = organizationId,
            AnimalId = request.IdAnimal,
            AnimalName = request.NombreAnimal.Trim(),
            Type = request.Tipo,
            Date = request.Fecha!.Value,
            Destination = request.Destino.Trim(),
            Responsible = request.Responsable.Trim(),
            Observation = request.Observacion.Trim()
        };

        dbContext.Set<FinalDestination>().Add(destination);
        await dbContext.SaveChangesAsync(cancellationToken);
        return ToResponse(destination);
    }

    private static RehabilitationProcessResponse ToResponse(RehabilitationProcess process) =>
        new(
            process.Id,
            process.AnimalId,
            process.AnimalName,
            process.Species,
            process.Stage,
            process.Status,
            process.EntryDate,
            process.Responsible,
            process.Progress,
            process.NextReviewDate,
            process.Observation);

    private static FinalDestinationResponse ToResponse(FinalDestination destination) =>
        new(
            destination.Id,
            destination.AnimalId,
            destination.AnimalName,
            destination.Type,
            destination.Date,
            destination.Destination,
            destination.Responsible,
            destination.Observation);
}
