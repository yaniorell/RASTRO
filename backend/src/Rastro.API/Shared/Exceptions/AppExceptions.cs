namespace Rastro.API.Shared.Exceptions;

/// <summary>
/// Base exception for controlled application errors mapped to RFC 7807 ProblemDetails.
/// </summary>
public abstract class AppException(int statusCode, string title, string message) : Exception(message)
{
    public int StatusCode { get; } = statusCode;
    public string Title { get; } = title;
}

public sealed class BadRequestException(string message, string title = "Solicitud inválida")
    : AppException(StatusCodes.Status400BadRequest, title, message);

public sealed class UnauthorizedException(string message = "No autenticado o credenciales inválidas.", string title = "No autorizado")
    : AppException(StatusCodes.Status401Unauthorized, title, message);

public sealed class ForbiddenException(string message = "No tienes permisos para realizar esta acción.", string title = "Acceso denegado")
    : AppException(StatusCodes.Status403Forbidden, title, message);

public sealed class NotFoundException(string message, string title = "Recurso no encontrado")
    : AppException(StatusCodes.Status404NotFound, title, message);

public sealed class ConflictException(string message, string title = "Conflicto con el estado actual")
    : AppException(StatusCodes.Status409Conflict, title, message);

public sealed class AppValidationException : AppException
{
    public IReadOnlyDictionary<string, string[]> Errors { get; }

    public AppValidationException(IReadOnlyDictionary<string, string[]> errors, string message = "Uno o más errores de validación ocurrieron.")
        : base(StatusCodes.Status400BadRequest, "Error de validación", message)
    {
        Errors = errors;
    }
}
