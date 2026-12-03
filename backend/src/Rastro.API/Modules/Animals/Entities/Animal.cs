using Rastro.API.Shared.Persistence;

namespace Rastro.API.Modules.Animals.Entities;

/// <summary>
/// Animal ingresado a una organización. El rescate vive en el mismo registro.
/// La anulación es lógica: el registro y su historial se conservan.
/// </summary>
public sealed class Animal : AuditableEntity
{
    public int OrganizationId { get; set; }
    public int? SpeciesId { get; set; }
    public string? InternalCode { get; set; }
    public string? Name { get; set; }
    public string Sex { get; set; } = string.Empty;
    public string? ApproximateAge { get; set; }
    public DateOnly AdmissionDate { get; set; }
    public string? AdmissionOrigin { get; set; }
    public string? RescueDescription { get; set; }
    public string GeneralStatus { get; set; } = string.Empty;
    public bool IsVoided { get; set; }
    public string? VoidReason { get; set; }
    public DateTime? VoidedAtUtc { get; set; }
    public int? VoidedByUserId { get; set; }

    public Species? Species { get; set; }
}
