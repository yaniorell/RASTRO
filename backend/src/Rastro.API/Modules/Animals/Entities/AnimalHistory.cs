using Rastro.API.Shared.Persistence;

namespace Rastro.API.Modules.Animals.Entities;

/// <summary>
/// Evento administrativo del registro: cambio de estado o nota general.
/// No almacena atenciones veterinarias ni procesos de rehabilitación.
/// Los eventos son inmutables.
/// </summary>
public sealed class AnimalHistory : BaseEntity
{
    public int AnimalId { get; set; }
    public string EventType { get; set; } = string.Empty;
    public string? PreviousStatus { get; set; }
    public string? NewStatus { get; set; }
    public string Description { get; set; } = string.Empty;
    public DateTime EventDateUtc { get; set; }
    public int ChangedByUserId { get; set; }
    public DateTime CreatedAtUtc { get; set; }

    public Animal Animal { get; set; } = null!;
}
