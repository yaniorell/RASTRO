using System.Text.Json.Serialization;

namespace Rastro.API.Modules.Organizations.DTOs;

public sealed record OrganizacionDto(
    [property: JsonPropertyName("idOrganizacion")] int IdOrganizacion,
    [property: JsonPropertyName("nombre")] string Nombre,
    [property: JsonPropertyName("descripcion")] string? Descripcion,
    [property: JsonPropertyName("direccion")] string? Direccion,
    [property: JsonPropertyName("telefono")] string? Telefono,
    [property: JsonPropertyName("correo")] string Correo,
    [property: JsonPropertyName("logoUrl")] string? LogoUrl,
    [property: JsonPropertyName("estadoRevision")] string EstadoRevision,
    [property: JsonPropertyName("fechaRegistro")] DateTime FechaRegistro);

public sealed record PublicacionDto(
    [property: JsonPropertyName("idPublicacion")] int IdPublicacion,
    [property: JsonPropertyName("idOrganizacion")] int IdOrganizacion,
    [property: JsonPropertyName("idUsuario")] int IdUsuario,
    [property: JsonPropertyName("titulo")] string Titulo,
    [property: JsonPropertyName("contenido")] string Contenido,
    [property: JsonPropertyName("tipo")] string Tipo,
    [property: JsonPropertyName("imagen")] string? Imagen,
    [property: JsonPropertyName("fechaPublicacion")] DateTime? FechaPublicacion,
    [property: JsonPropertyName("estado")] string Estado);

public sealed record CampanaDto(
    [property: JsonPropertyName("idCampana")] int IdCampana,
    [property: JsonPropertyName("idOrganizacion")] int IdOrganizacion,
    [property: JsonPropertyName("titulo")] string Titulo,
    [property: JsonPropertyName("descripcion")] string Descripcion,
    [property: JsonPropertyName("tipo")] string Tipo,
    [property: JsonPropertyName("fechaInicio")] DateOnly FechaInicio,
    [property: JsonPropertyName("fechaFin")] DateOnly? FechaFin,
    [property: JsonPropertyName("estado")] string Estado);

public sealed record CanalDonacionDto(
    [property: JsonPropertyName("idCanal")] int IdCanal,
    [property: JsonPropertyName("idOrganizacion")] int IdOrganizacion,
    [property: JsonPropertyName("tipo")] string Tipo,
    [property: JsonPropertyName("detalle")] string Detalle,
    [property: JsonPropertyName("activo")] bool Activo);

public sealed record NecesidadDto(
    [property: JsonPropertyName("idNecesidad")] int IdNecesidad,
    [property: JsonPropertyName("idOrganizacion")] int IdOrganizacion,
    [property: JsonPropertyName("descripcion")] string Descripcion,
    [property: JsonPropertyName("prioridad")] string Prioridad,
    [property: JsonPropertyName("estado")] string Estado);
