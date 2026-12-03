using Rastro.API.Shared.Persistence;

namespace Rastro.API.Modules.Citizens.Entities;

/// <summary>
/// Wildlife incident report submitted by an authenticated citizen.
/// Represents a citizen observation/request for attention, never a canonical Animal record.
/// </summary>
public sealed class CitizenReport : AuditableEntity
{
    public Guid TrackingCode { get; set; }
    public int ReporterUserId { get; set; }
    public int? AssignedOrganizationId { get; set; }
    public int? ReviewerUserId { get; set; }

    public string IncidentType { get; set; } = "other";
    public string Description { get; set; } = string.Empty;
    public string? ObservedSpeciesText { get; set; }
    public int EstimatedCount { get; set; } = 1;
    public DateTime ObservedAtUtc { get; set; }

    public string Department { get; set; } = string.Empty;
    public string Municipality { get; set; } = string.Empty;
    public string GeneralZone { get; set; } = string.Empty;
    public string? ExactAddressReference { get; set; }
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
    public string? ContactPhone { get; set; }

    public string Status { get; set; } = "received";
    public string? PublicResolutionSummary { get; set; }
    public DateTime? ReviewedAtUtc { get; set; }
    public DateTime? ClosedAtUtc { get; set; }
    public byte[] RowVersion { get; set; } = [];

    public ICollection<ReportEvidence> Evidences { get; set; } = [];
    public ICollection<ReportStatusHistory> StatusHistory { get; set; } = [];
}
