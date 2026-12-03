namespace Rastro.API.Modules.Citizens.Services;

/// <summary>
/// Integration contract exposed to Module 3 (Animals) so a validated citizen report
/// can be explicitly linked when an Animal intake record is created, without creating
/// a premature Animal foreign key in Module 2.
/// </summary>
public interface ICitizenReportIntegrationService
{
    Task MarkReportLinkedAsync(
        int reportId,
        int organizationId,
        int reviewerUserId,
        string? publicComment = null,
        CancellationToken cancellationToken = default);
}
