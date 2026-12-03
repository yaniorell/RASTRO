namespace Rastro.API.Modules.Citizens.Services;

public sealed record StoredEvidenceFile(
    string StoredFileName,
    string OriginalFileName,
    string ContentType,
    long SizeBytes,
    string StorageKey);

/// <summary>
/// Abstraction for storing and retrieving private report evidence files,
/// decoupled from local disk to allow migrating to object storage later.
/// </summary>
public interface IReportEvidenceStorage
{
    Task<StoredEvidenceFile> SaveImageAsync(
        IFormFile file,
        CancellationToken cancellationToken = default);

    Task<Stream> OpenReadAsync(
        string storageKey,
        CancellationToken cancellationToken = default);

    Task DeleteIfExistsAsync(
        string storageKey,
        CancellationToken cancellationToken = default);
}
