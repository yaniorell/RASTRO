using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Rastro.API.Modules.Organizations.DTOs;

public class PublicacionRequest
{
    [Required(ErrorMessage = "El titulo es obligatorio.")]
    [StringLength(200, MinimumLength = 3, ErrorMessage = "El titulo debe tener entre 3 y 200 caracteres.")]
    [JsonPropertyName("titulo")]
    public string Titulo { get; set; } = string.Empty;

    [Required(ErrorMessage = "El contenido es obligatorio.")]
    [StringLength(4000, MinimumLength = 3, ErrorMessage = "El contenido debe tener entre 3 y 4000 caracteres.")]
    [JsonPropertyName("contenido")]
    public string Contenido { get; set; } = string.Empty;

    [Required(ErrorMessage = "El tipo es obligatorio.")]
    [StringLength(30, ErrorMessage = "El tipo no puede superar los 30 caracteres.")]
    [JsonPropertyName("tipo")]
    public string Tipo { get; set; } = string.Empty;

    [StringLength(300, ErrorMessage = "La imagen no puede superar los 300 caracteres.")]
    [JsonPropertyName("imagen")]
    public string? Imagen { get; set; }

    // Opcional: si no se envia, al crear queda en borrador y al editar se conserva el estado actual.
    [JsonPropertyName("estado")]
    public string? Estado { get; set; }
}
