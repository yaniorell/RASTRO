using Rastro.API.Shared.Persistence;

namespace Rastro.API.Modules.Citizens.Entities;

/// <summary>
/// Citizen request to collaborate or volunteer with an approved organization.
/// Distinct from an OrganizationMember formal membership.
/// </summary>
public sealed class ParticipationRequest : AuditableEntity
{
    public int CitizenUserId { get; set; }
    public int OrganizationId { get; set; }
    public int? ReviewedByUserId { get; set; }

    public string ReferenceType { get; set; } = "general";
    public int? ReferenceId { get; set; }
    public string ReferenceKey { get; set; } = "general";
    public string? ReferenceTitleSnapshot { get; set; }

    public string InterestArea { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string? Availability { get; set; }

    public string Status { get; set; } = "pending";
    public string? OrganizationResponse { get; set; }
    public DateTime? ReviewedAtUtc { get; set; }
    public byte[] RowVersion { get; set; } = [];
}
