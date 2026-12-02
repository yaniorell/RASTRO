using Rastro.API.Shared.Persistence;

namespace Rastro.API.Modules.Organizations.Entities;

public sealed class Publication : AuditableEntity
{
    public int OrganizationId { get; set; }
    public int AuthorUserId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string Type { get; set; } = "news";
    public string? ImageUrl { get; set; }
    public string Status { get; set; } = "draft";
    public DateTime? PublishedAtUtc { get; set; }
}
