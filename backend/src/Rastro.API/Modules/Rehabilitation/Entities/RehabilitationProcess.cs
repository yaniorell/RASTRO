using Rastro.API.Shared.Persistence;

namespace Rastro.API.Modules.Rehabilitation.Entities;

public sealed class RehabilitationProcess : AuditableEntity
{
    public int OrganizationId { get; set; }
    public int AnimalId { get; set; }
    public string AnimalName { get; set; } = string.Empty;
    public string Species { get; set; } = string.Empty;
    public string Stage { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateOnly EntryDate { get; set; }
    public string Responsible { get; set; } = string.Empty;
    public int Progress { get; set; }
    public DateOnly NextReviewDate { get; set; }
    public string Observation { get; set; } = string.Empty;
}
