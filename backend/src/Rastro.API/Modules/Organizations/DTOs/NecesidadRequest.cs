using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Rastro.API.Modules.Organizations.DTOs;

public class NecesidadRequest
{
    [Required(ErrorMessage = "La descripcion es obligatoria.")]
    [StringLength(500, MinimumLength = 3, ErrorMessage = "La descripcion debe tener entre 3 y 500 caracteres.")]
    [JsonPropertyName("descripcion")]
    public string Descripcion { get; set; } = string.Empty;

    [Required(ErrorMessage = "La prioridad es obligatoria.")]
    [JsonPropertyName("prioridad")]
    public string Prioridad { get; set; } = string.Empty;

    // Solo se usa al editar. Al crear, la necesidad siempre empieza abierta.
    [JsonPropertyName("estado")]
    public string? Estado { get; set; }
}
