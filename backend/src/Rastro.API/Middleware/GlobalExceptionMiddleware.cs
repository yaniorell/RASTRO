using Microsoft.AspNetCore.Mvc;
using Rastro.API.Shared.Exceptions;

namespace Rastro.API.Middleware;

/// <summary>
/// Central exception handler returning RFC 7807 ProblemDetails compatible with frontend apiClient.
/// </summary>
public sealed class GlobalExceptionMiddleware(
    RequestDelegate next,
    ILogger<GlobalExceptionMiddleware> logger,
    IHostEnvironment environment)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        if (context.Response.HasStarted)
        {
            logger.LogWarning(exception, "No se puede escribir ProblemDetails porque la respuesta ya inició.");
            throw exception;
        }

        var (statusCode, title, detail, errors) = exception switch
        {
            AppValidationException validationEx => (
                validationEx.StatusCode,
                validationEx.Title,
                validationEx.Message,
                validationEx.Errors),
            AppException appEx => (
                appEx.StatusCode,
                appEx.Title,
                appEx.Message,
                (IReadOnlyDictionary<string, string[]>?)null),
            _ => (
                StatusCodes.Status500InternalServerError,
                "Error interno del servidor",
                environment.IsDevelopment()
                    ? exception.Message
                    : "Ocurrió un error inesperado al procesar la solicitud.",
                (IReadOnlyDictionary<string, string[]>?)null)
        };

        if (statusCode >= StatusCodes.Status500InternalServerError)
        {
            logger.LogError(exception, "Error no controlado en {Method} {Path}", context.Request.Method, context.Request.Path);
        }
        else
        {
            logger.LogWarning("Error controlado ({StatusCode}) en {Method} {Path}: {Message}",
                statusCode, context.Request.Method, context.Request.Path, exception.Message);
        }

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = detail,
            Instance = context.Request.Path
        };

        problemDetails.Extensions["traceId"] = context.TraceIdentifier;
        if (errors is not null)
        {
            problemDetails.Extensions["errors"] = errors;
        }

        context.Response.StatusCode = statusCode;
        await context.Response.WriteAsJsonAsync(
            problemDetails,
            options: null,
            contentType: "application/problem+json",
            cancellationToken: context.RequestAborted);
    }
}
