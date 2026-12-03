using System.Text.Json.Serialization;

namespace Rastro.API.Modules.Animals.DTOs;

public sealed record EspecieDto(
    [property: JsonPropertyName("idEspecie")] int IdEspecie,
    [property: JsonPropertyName("nombreComun")] string NombreComun,
    [property: JsonPropertyName("nombreCientifico")] string? NombreCientifico,
    [property: JsonPropertyName("activo")] bool Activo,
    [property: JsonPropertyName("fechaCreacion")] DateTime FechaCreacion,
    [property: JsonPropertyName("fechaActualizacion")] DateTime? FechaActualizacion);
