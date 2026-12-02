using Rastro.API.Shared.Persistence;

namespace Rastro.API.Modules.Organizations.Entities;

public sealed class OrganizationProfile : AuditableEntity
{
    public int OrganizationId { get; set; }
    public string? Description { get; set; }
    public string? Address { get; set; }
    public string? Phone { get; set; }
    public string? LogoUrl { get; set; }
}
