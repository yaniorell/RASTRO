using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Rastro.API.Modules.Organizations.DTOs;

public class CanalDonacionRequest
{
    [Required(ErrorMessage = "El tipo es obligatorio.")]
    [JsonPropertyName("tipo")]
    public string Tipo { get; set; } = string.Empty;

    [Required(ErrorMessage = "El detalle es obligatorio.")]
    [StringLength(500, MinimumLength = 3, ErrorMessage = "El detalle debe tener entre 3 y 500 caracteres.")]
    [JsonPropertyName("detalle")]
    public string Detalle { get; set; } = string.Empty;

    // Opcional: si no se envia, al crear queda activo y al editar se conserva el valor actual.
    [JsonPropertyName("activo")]
    public bool? Activo { get; set; }
}
