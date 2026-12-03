using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Rastro.API.Modules.Citizens.DTOs;

public sealed record PerfilCiudadanoDto(
    [property: JsonPropertyName("idUsuario")] int IdUsuario,
    [property: JsonPropertyName("nombre")] string Nombre,
    [property: JsonPropertyName("correo")] string Correo,
    [property: JsonPropertyName("fotoUrl")] string? FotoUrl,
    [property: JsonPropertyName("telefono")] string? Telefono,
    [property: JsonPropertyName("departamento")] string? Departamento,
    [property: JsonPropertyName("municipio")] string? Municipio,
    [property: JsonPropertyName("zonaReferencia")] string? ZonaReferencia,
    [property: JsonPropertyName("habilidades")] string? Habilidades,
    [property: JsonPropertyName("disponibilidad")] string? Disponibilidad,
    [property: JsonPropertyName("aceptaPoliticaPrivacidad")] bool AceptaPoliticaPrivacidad,
    [property: JsonPropertyName("perfilCompleto")] bool PerfilCompleto,
    [property: JsonPropertyName("fechaActualizacionUtc")] DateTime? FechaActualizacionUtc);

public sealed class ActualizarPerfilCiudadanoRequest
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(150, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 150 caracteres.")]
    [JsonPropertyName("nombre")]
    public string Nombre { get; init; } = string.Empty;

    [StringLength(30, ErrorMessage = "El teléfono no puede superar 30 caracteres.")]
    [JsonPropertyName("telefono")]
    public string? Telefono { get; init; }

    [StringLength(100, ErrorMessage = "El departamento no puede superar 100 caracteres.")]
    [JsonPropertyName("departamento")]
    public string? Departamento { get; init; }

    [StringLength(100, ErrorMessage = "El municipio no puede superar 100 caracteres.")]
    [JsonPropertyName("municipio")]
    public string? Municipio { get; init; }

    [StringLength(200, ErrorMessage = "La zona de referencia no puede superar 200 caracteres.")]
    [JsonPropertyName("zonaReferencia")]
    public string? ZonaReferencia { get; init; }

    [StringLength(500, ErrorMessage = "Las habilidades no pueden superar 500 caracteres.")]
    [JsonPropertyName("habilidades")]
    public string? Habilidades { get; init; }

    [StringLength(200, ErrorMessage = "La disponibilidad no puede superar 200 caracteres.")]
    [JsonPropertyName("disponibilidad")]
    public string? Disponibilidad { get; init; }

    [JsonPropertyName("aceptaPoliticaPrivacidad")]
    public bool AceptaPoliticaPrivacidad { get; init; }
}
