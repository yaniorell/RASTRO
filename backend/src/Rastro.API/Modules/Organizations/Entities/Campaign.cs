using Rastro.API.Shared.Persistence;

namespace Rastro.API.Modules.Organizations.Entities;

public sealed class Campaign : AuditableEntity
{
    public int OrganizationId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Type { get; set; } = "awareness";
    public DateOnly StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public string Status { get; set; } = "draft";
}
