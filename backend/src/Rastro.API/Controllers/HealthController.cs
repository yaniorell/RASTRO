using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Rastro.API.Infrastructure.Health;
using Rastro.API.Shared.Constants;

namespace Rastro.API.Controllers;

[ApiController]
[Route($"{ApiRoutes.Prefix}/health")]
[AllowAnonymous]
public sealed class HealthController(IHealthCheckService healthCheckService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(HealthStatusResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(HealthStatusResponse), StatusCodes.Status503ServiceUnavailable)]
    public async Task<ActionResult<HealthStatusResponse>> GetHealth(CancellationToken cancellationToken)
    {
        var result = await healthCheckService.CheckAsync(cancellationToken);
        var statusCode = result.Database.Status == "Healthy"
            ? StatusCodes.Status200OK
            : StatusCodes.Status503ServiceUnavailable;

        return StatusCode(statusCode, result);
    }
}
