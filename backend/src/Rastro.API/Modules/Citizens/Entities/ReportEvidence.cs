using Rastro.API.Shared.Persistence;

namespace Rastro.API.Modules.Citizens.Entities;

/// <summary>
/// Private photographic evidence attached to a citizen report.
/// </summary>
public sealed class ReportEvidence : BaseEntity
{
    public int ReportId { get; set; }
    public int UploadedByUserId { get; set; }
    public string StoredFileName { get; set; } = string.Empty;
    public string OriginalFileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long SizeBytes { get; set; }
    public string StorageKey { get; set; } = string.Empty;
    public string? Caption { get; set; }
    public DateTime CreatedAtUtc { get; set; }

    public CitizenReport Report { get; set; } = null!;
}
