using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Rastro.API.Shared.Interfaces;

namespace Rastro.API.Infrastructure.Authentication;

public sealed class RegisterRequest
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(150, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 150 caracteres.")]
    [JsonPropertyName("nombre")]
    public string Nombre { get; init; } = string.Empty;

    [Required(ErrorMessage = "El correo es obligatorio.")]
    [EmailAddress(ErrorMessage = "El formato del correo no es válido.")]
    [StringLength(150)]
    [JsonPropertyName("correo")]
    public string Correo { get; init; } = string.Empty;

    [Required(ErrorMessage = "La contraseña es obligatoria.")]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "La contraseña debe tener al menos 8 caracteres.")]
    [JsonPropertyName("password")]
    public string Password { get; init; } = string.Empty;
}

public sealed class LoginRequest
{
    [Required(ErrorMessage = "El correo es obligatorio.")]
    [EmailAddress(ErrorMessage = "El formato del correo no es válido.")]
    [JsonPropertyName("correo")]
    public string Correo { get; init; } = string.Empty;

    [Required(ErrorMessage = "La contraseña es obligatoria.")]
    [JsonPropertyName("password")]
    public string Password { get; init; } = string.Empty;

    [JsonPropertyName("idOrganizacion")]
    public int? IdOrganizacion { get; init; }
}

public sealed record UserOrganizationDto(
    [property: JsonPropertyName("idOrganizacion")] int IdOrganizacion,
    [property: JsonPropertyName("nombre")] string Nombre,
    [property: JsonPropertyName("estadoRevision")] string EstadoRevision,
    [property: JsonPropertyName("rol")] string Rol);

public sealed record UserProfileResponse(
    [property: JsonPropertyName("idUsuario")] int IdUsuario,
    [property: JsonPropertyName("nombre")] string Nombre,
    [property: JsonPropertyName("correo")] string Correo,
    [property: JsonPropertyName("fotoUrl")] string? FotoUrl,
    [property: JsonPropertyName("rol")] string Rol,
    [property: JsonPropertyName("idOrganizacion")] int? IdOrganizacion,
    [property: JsonPropertyName("rolesGlobales")] IReadOnlyList<string> RolesGlobales,
    [property: JsonPropertyName("organizaciones")] IReadOnlyList<UserOrganizationDto> Organizaciones)
{
    public static UserProfileResponse FromMembershipInfos(
        int userId,
        string fullName,
        string email,
        string? photoUrl,
        IReadOnlyList<string> globalRoles,
        IReadOnlyList<OrganizationMembershipInfo> memberships,
        OrganizationMembershipInfo? activeMembership,
        string effectiveRole) =>
        new(
            IdUsuario: userId,
            Nombre: fullName,
            Correo: email,
            FotoUrl: photoUrl,
            Rol: effectiveRole,
            IdOrganizacion: activeMembership?.IdOrganizacion,
            RolesGlobales: globalRoles,
            Organizaciones: memberships
                .Select(m => new UserOrganizationDto(m.IdOrganizacion, m.Nombre, m.EstadoRevision, m.Rol))
                .ToArray());
}

public sealed record AuthResponse(
    [property: JsonPropertyName("accessToken")] string AccessToken,
    [property: JsonPropertyName("tokenType")] string TokenType,
    [property: JsonPropertyName("expiresAtUtc")] DateTime ExpiresAtUtc,
    [property: JsonPropertyName("usuario")] UserProfileResponse Usuario);
