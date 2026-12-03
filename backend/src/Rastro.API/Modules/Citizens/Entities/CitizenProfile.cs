using Rastro.API.Shared.Persistence;

namespace Rastro.API.Modules.Citizens.Entities;

/// <summary>
/// Complementary profile data for a registered user acting as a citizen.
/// Extends ApplicationUser 1:1 without duplicating identity credentials or roles.
/// </summary>
public sealed class CitizenProfile : AuditableEntity
{
    public int UserId { get; set; }
    public string? ContactPhone { get; set; }
    public string? Department { get; set; }
    public string? Municipality { get; set; }
    public string? ReferenceZone { get; set; }
    public string? SkillsSummary { get; set; }
    public string? Availability { get; set; }
    public bool AcceptsPrivacyPolicy { get; set; }
    public DateTime? PolicyAcceptedAtUtc { get; set; }
}
