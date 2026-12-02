using Rastro.API.Shared.Persistence;

namespace Rastro.API.Modules.Organizations.Entities;

public sealed class DonationChannel : AuditableEntity
{
    public int OrganizationId { get; set; }
    public string Type { get; set; } = "link";
    public string Detail { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
}
