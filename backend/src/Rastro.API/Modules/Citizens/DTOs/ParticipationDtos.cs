using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Rastro.API.Modules.Citizens.DTOs;

public sealed record SolicitudParticipacionDto(
    [property: JsonPropertyName("idSolicitud")] int IdSolicitud,
    [property: JsonPropertyName("idCiudadano")] int IdCiudadano,
    [property: JsonPropertyName("nombreCiudadano")] string? NombreCiudadano,
    [property: JsonPropertyName("idOrganizacion")] int IdOrganizacion,
    [property: JsonPropertyName("nombreOrganizacion")] string NombreOrganizacion,
    [property: JsonPropertyName("tipoReferencia")] string TipoReferencia,
    [property: JsonPropertyName("idReferencia")] int? IdReferencia,
    [property: JsonPropertyName("tituloReferencia")] string? TituloReferencia,
    [property: JsonPropertyName("areaInteres")] string AreaInteres,
    [property: JsonPropertyName("mensaje")] string Mensaje,
    [property: JsonPropertyName("disponibilidad")] string? Disponibilidad,
    [property: JsonPropertyName("estado")] string Estado,
    [property: JsonPropertyName("respuestaOrganizacion")] string? RespuestaOrganizacion,
    [property: JsonPropertyName("fechaCreacionUtc")] DateTime FechaCreacionUtc,
    [property: JsonPropertyName("fechaRevisionUtc")] DateTime? FechaRevisionUtc);

public sealed class CrearSolicitudParticipacionRequest
{
    [Required(ErrorMessage = "La organización es obligatoria.")]
    [Range(1, int.MaxValue, ErrorMessage = "El identificador de organización debe ser positivo.")]
    [JsonPropertyName("idOrganizacion")]
    public int IdOrganizacion { get; init; }

    [Required(ErrorMessage = "El tipo de referencia es obligatorio.")]
    [JsonPropertyName("tipoReferencia")]
    public string TipoReferencia { get; init; } = "general";

    [JsonPropertyName("idReferencia")]
    public int? IdReferencia { get; init; }

    [Required(ErrorMessage = "El área de interés es obligatoria.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "El área de interés debe tener entre 2 y 100 caracteres.")]
    [JsonPropertyName("areaInteres")]
    public string AreaInteres { get; init; } = string.Empty;

    [Required(ErrorMessage = "El mensaje es obligatorio.")]
    [StringLength(1500, MinimumLength = 10, ErrorMessage = "El mensaje debe tener entre 10 y 1500 caracteres.")]
    [JsonPropertyName("mensaje")]
    public string Mensaje { get; init; } = string.Empty;

    [StringLength(200, ErrorMessage = "La disponibilidad no puede superar 200 caracteres.")]
    [JsonPropertyName("disponibilidad")]
    public string? Disponibilidad { get; init; }
}

public sealed class ResolverSolicitudParticipacionRequest
{
    [Required(ErrorMessage = "El nuevo estado es obligatorio.")]
    [JsonPropertyName("estado")]
    public string Estado { get; init; } = string.Empty;

    [StringLength(1000, ErrorMessage = "La respuesta no puede superar 1000 caracteres.")]
    [JsonPropertyName("respuestaOrganizacion")]
    public string? RespuestaOrganizacion { get; init; }
}
