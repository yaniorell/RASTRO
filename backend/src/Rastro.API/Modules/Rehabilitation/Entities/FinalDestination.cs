using Rastro.API.Shared.Persistence;

namespace Rastro.API.Modules.Rehabilitation.Entities;

public sealed class FinalDestination : AuditableEntity
{
    public int OrganizationId { get; set; }
    public int AnimalId { get; set; }
    public string AnimalName { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public DateOnly Date { get; set; }
    public string Destination { get; set; } = string.Empty;
    public string Responsible { get; set; } = string.Empty;
    public string Observation { get; set; } = string.Empty;
}
