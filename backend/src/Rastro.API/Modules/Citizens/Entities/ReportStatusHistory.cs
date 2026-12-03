using Rastro.API.Shared.Persistence;

namespace Rastro.API.Modules.Citizens.Entities;

/// <summary>
/// Immutable audit entry recording every status or assignment transition on a citizen report.
/// </summary>
public sealed class ReportStatusHistory : BaseEntity
{
    public int ReportId { get; set; }
    public int ChangedByUserId { get; set; }
    public int? TargetOrganizationId { get; set; }
    public string? PreviousStatus { get; set; }
    public string NewStatus { get; set; } = string.Empty;
    public string? PublicComment { get; set; }
    public string? InternalComment { get; set; }
    public DateTime ChangedAtUtc { get; set; }

    public CitizenReport Report { get; set; } = null!;
}
