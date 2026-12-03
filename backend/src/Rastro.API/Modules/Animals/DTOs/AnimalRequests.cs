using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Rastro.API.Modules.Animals.DTOs;

public sealed class AnimalRequest
{
    [JsonPropertyName("idEspecie")]
    public int? IdEspecie { get; set; }

    [StringLength(50, ErrorMessage = "El código interno no puede superar los 50 caracteres.")]
    [JsonPropertyName("codigoInterno")]
    public string? CodigoInterno { get; set; }

    [StringLength(100, ErrorMessage = "El nombre no puede superar los 100 caracteres.")]
    [JsonPropertyName("nombre")]
    public string? Nombre { get; set; }

    [Required(ErrorMessage = "El sexo es obligatorio.")]
    [StringLength(20, ErrorMessage = "El sexo no puede superar los 20 caracteres.")]
    [JsonPropertyName("sexo")]
    public string Sexo { get; set; } = string.Empty;

    [StringLength(50, ErrorMessage = "La edad aproximada no puede superar los 50 caracteres.")]
    [JsonPropertyName("edadAproximada")]
    public string? EdadAproximada { get; set; }

    [Required(ErrorMessage = "La fecha de ingreso es obligatoria.")]
    [JsonPropertyName("fechaIngreso")]
    public DateOnly? FechaIngreso { get; set; }

    [StringLength(200, ErrorMessage = "El origen de ingreso no puede superar los 200 caracteres.")]
    [JsonPropertyName("origenIngreso")]
    public string? OrigenIngreso { get; set; }

    [StringLength(4000, ErrorMessage = "La descripción del rescate no puede superar los 4000 caracteres.")]
    [JsonPropertyName("descripcionRescate")]
    public string? DescripcionRescate { get; set; }
}

public sealed class AnularAnimalRequest
{
    [Required(ErrorMessage = "El motivo de anulación es obligatorio.")]
    [StringLength(500, MinimumLength = 5, ErrorMessage = "El motivo debe tener entre 5 y 500 caracteres.")]
    [JsonPropertyName("motivo")]
    public string Motivo { get; set; } = string.Empty;
}

public sealed class AnimalListQuery
{
    public string? Search { get; init; }
    public int? IdEspecie { get; init; }
    public string? EstadoGeneral { get; init; }
    public bool IncluirAnulados { get; init; }
}

public sealed class EventoGeneralRequest
{
    [Required(ErrorMessage = "La descripción del evento es obligatoria.")]
    [StringLength(1000, MinimumLength = 3, ErrorMessage = "La descripción debe tener entre 3 y 1000 caracteres.")]
    [JsonPropertyName("descripcion")]
    public string Descripcion { get; set; } = string.Empty;
}

public sealed class CambiarEstadoAnimalRequest
{
    [Required(ErrorMessage = "El nuevo estado es obligatorio.")]
    [StringLength(30, ErrorMessage = "El estado no puede superar los 30 caracteres.")]
    [JsonPropertyName("estadoNuevo")]
    public string EstadoNuevo { get; set; } = string.Empty;

    [Required(ErrorMessage = "La descripción del cambio de estado es obligatoria.")]
    [StringLength(1000, MinimumLength = 3, ErrorMessage = "La descripción debe tener entre 3 y 1000 caracteres.")]
    [JsonPropertyName("descripcion")]
    public string Descripcion { get; set; } = string.Empty;
}
