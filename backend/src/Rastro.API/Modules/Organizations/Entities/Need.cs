using Rastro.API.Shared.Persistence;

namespace Rastro.API.Modules.Organizations.Entities;

public sealed class Need : AuditableEntity
{
    public int OrganizationId { get; set; }
    public string Description { get; set; } = string.Empty;
    public string Priority { get; set; } = "medium";
    public string Status { get; set; } = "open";
}
