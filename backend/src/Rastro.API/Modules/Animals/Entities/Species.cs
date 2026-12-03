using Rastro.API.Shared.Persistence;

namespace Rastro.API.Modules.Animals.Entities;

/// <summary>
/// Catálogo compartido de especies. No pertenece a una organización.
/// </summary>
public sealed class Species : AuditableEntity
{
    public string CommonName { get; set; } = string.Empty;
    public string? ScientificName { get; set; }
    public bool IsActive { get; set; } = true;
}
