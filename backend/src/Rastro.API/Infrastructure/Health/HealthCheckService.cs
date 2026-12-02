using Microsoft.EntityFrameworkCore;
using Rastro.API.Infrastructure.Persistence;
using Rastro.API.Shared.Interfaces;

namespace Rastro.API.Infrastructure.Health;

public sealed record HealthStatusResponse(
    string Status,
    DateTime TimestampUtc,
    ApiHealthComponent Api,
    DatabaseHealthComponent Database);

public sealed record ApiHealthComponent(string Status, string Environment);

public sealed record DatabaseHealthComponent(string Status, string Provider, string? Message = null);

public interface IHealthCheckService
{
    Task<HealthStatusResponse> CheckAsync(CancellationToken cancellationToken = default);
}

public sealed class HealthCheckService(
    AppDbContext dbContext,
    IHostEnvironment hostEnvironment,
    IDateTimeProvider dateTimeProvider,
    ILogger<HealthCheckService> logger) : IHealthCheckService
{
    public async Task<HealthStatusResponse> CheckAsync(CancellationToken cancellationToken = default)
    {
        var apiComponent = new ApiHealthComponent("Healthy", hostEnvironment.EnvironmentName);
        DatabaseHealthComponent dbComponent;

        try
        {
            var canConnect = await dbContext.Database.CanConnectAsync(cancellationToken);
            if (canConnect)
            {
                await dbContext.Database.ExecuteSqlRawAsync("SELECT 1", cancellationToken);
                dbComponent = new DatabaseHealthComponent("Healthy", "SqlServer");
            }
            else
            {
                dbComponent = new DatabaseHealthComponent("Unhealthy", "SqlServer", "No se pudo establecer conexión con SQL Server.");
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Fallo en verificación de salud de SQL Server.");
            dbComponent = new DatabaseHealthComponent("Unhealthy", "SqlServer", "Error de conectividad con SQL Server.");
        }

        var overallStatus = dbComponent.Status == "Healthy" ? "Healthy" : "Degraded";
        return new HealthStatusResponse(overallStatus, dateTimeProvider.UtcNow, apiComponent, dbComponent);
    }
}
