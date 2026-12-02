using Microsoft.AspNetCore.Identity;
using Rastro.API.Shared.Persistence;

namespace Rastro.API.Infrastructure.Identity;

/// <summary>
/// Central user identity entity. Does not store a single Role or OrganizationId column
/// so users can act globally or belong to multiple organizations.
/// </summary>
public sealed class ApplicationUser : IdentityUser<int>
{
    public string FullName { get; set; } = string.Empty;
    public string? PhotoUrl { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? UpdatedAtUtc { get; set; }

    public ICollection<OrganizationMember> OrganizationMemberships { get; set; } = [];
}

/// <summary>
/// Global identity role (administradorPlataforma, ciudadano).
/// </summary>
public sealed class ApplicationRole : IdentityRole<int>
{
    public string? Description { get; set; }
}

/// <summary>
/// Minimal shared organization anchor entity for multi-organization foreign keys.
/// Functional CRUD, campaigns, and publications belong to the Organizations module.
/// </summary>
public sealed class Organization : AuditableEntity
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string ReviewStatus { get; set; } = "pendiente";
    public bool IsActive { get; set; } = true;

    public ICollection<OrganizationMember> Members { get; set; } = [];
}

/// <summary>
/// Represents a user's membership and contextual role within a specific organization.
/// </summary>
public sealed class OrganizationMember : BaseEntity
{
    public int UserId { get; set; }
    public int OrganizationId { get; set; }
    public string Role { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTime JoinedAtUtc { get; set; }

    public ApplicationUser User { get; set; } = null!;
    public Organization Organization { get; set; } = null!;
}
