using System.ComponentModel.DataAnnotations;

namespace Rastro.API.Modules.Rehabilitation.DTOs;

public sealed record RehabilitationProcessResponse(
    int IdProceso,
    int IdAnimal,
    string NombreAnimal,
    string Especie,
    string Estado,
    string EstadoProceso,
    DateOnly FechaIngreso,
    string Responsable,
    int Progreso,
    DateOnly ProximaRevision,
    string Observacion);

public sealed class CreateRehabilitationProcessRequest
{
    [Range(1, int.MaxValue)]
    public int IdAnimal { get; init; }

    [Required, StringLength(150, MinimumLength = 1)]
    public required string NombreAnimal { get; init; }

    [Required, StringLength(120, MinimumLength = 1)]
    public required string Especie { get; init; }

    [Required]
    [RegularExpression("^(En evaluación|En rehabilitación|Preparación para liberación|En observación)$")]
    public required string Estado { get; init; }

    [Required]
    [RegularExpression("^(Activo|Completado|Trasladado)$")]
    public required string EstadoProceso { get; init; }

    [Required]
    public DateOnly? FechaIngreso { get; init; }

    [Required, StringLength(150, MinimumLength = 1)]
    public required string Responsable { get; init; }

    [Range(0, 100)]
    public int Progreso { get; init; }

    [Required]
    public DateOnly? ProximaRevision { get; init; }

    [StringLength(2000)]
    public string Observacion { get; init; } = string.Empty;
}

public sealed record FinalDestinationResponse(
    int IdDestino,
    int IdAnimal,
    string NombreAnimal,
    string Tipo,
    DateOnly Fecha,
    string Destino,
    string Responsable,
    string Observacion);

public sealed class CreateFinalDestinationRequest
{
    [Range(1, int.MaxValue)]
    public int IdAnimal { get; init; }

    [Required, StringLength(150, MinimumLength = 1)]
    public required string NombreAnimal { get; init; }

    [Required]
    [RegularExpression("^(Liberación|Traslado|Cuidado permanente)$")]
    public required string Tipo { get; init; }

    [Required]
    public DateOnly? Fecha { get; init; }

    [Required, StringLength(250, MinimumLength = 1)]
    public required string Destino { get; init; }

    [Required, StringLength(150, MinimumLength = 1)]
    public required string Responsable { get; init; }

    [StringLength(2000)]
    public string Observacion { get; init; } = string.Empty;
}
