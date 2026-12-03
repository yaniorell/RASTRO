using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Rastro.API.Modules.Animals.DTOs;

public sealed class EspecieRequest
{
    [Required(ErrorMessage = "El nombre común es obligatorio.")]
    [StringLength(150, MinimumLength = 2, ErrorMessage = "El nombre común debe tener entre 2 y 150 caracteres.")]
    [JsonPropertyName("nombreComun")]
    public string NombreComun { get; set; } = string.Empty;

    [StringLength(200, ErrorMessage = "El nombre científico no puede superar los 200 caracteres.")]
    [JsonPropertyName("nombreCientifico")]
    public string? NombreCientifico { get; set; }
}

public sealed class EspecieActivaRequest
{
    [Required(ErrorMessage = "El estado activo es obligatorio.")]
    [JsonPropertyName("activo")]
    public bool? Activo { get; set; }
}
