using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Rastro.API.Modules.Organizations.DTOs;

public class CampanaRequest
{
    [Required(ErrorMessage = "El titulo es obligatorio.")]
    [StringLength(200, MinimumLength = 3, ErrorMessage = "El titulo debe tener entre 3 y 200 caracteres.")]
    [JsonPropertyName("titulo")]
    public string Titulo { get; set; } = string.Empty;

    [Required(ErrorMessage = "La descripcion es obligatoria.")]
    [StringLength(4000, MinimumLength = 3, ErrorMessage = "La descripcion debe tener entre 3 y 4000 caracteres.")]
    [JsonPropertyName("descripcion")]
    public string Descripcion { get; set; } = string.Empty;

    [Required(ErrorMessage = "El tipo es obligatorio.")]
    [JsonPropertyName("tipo")]
    public string Tipo { get; set; } = string.Empty;

    // Nullable para que [Required] detecte cuando el cliente no la envia.
    [Required(ErrorMessage = "La fecha de inicio es obligatoria.")]
    [JsonPropertyName("fechaInicio")]
    public DateOnly? FechaInicio { get; set; }

    [JsonPropertyName("fechaFin")]
    public DateOnly? FechaFin { get; set; }

    // Opcional: si no se envia, al crear queda en borrador y al editar se conserva el estado actual.
    [JsonPropertyName("estado")]
    public string? Estado { get; set; }
}
