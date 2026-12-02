namespace Rastro.API.Shared.Interfaces;

/// <summary>
/// Contract implemented by each functional module to register its DI services
/// without modifying Program.cs.
/// </summary>
public interface IModuleInstaller
{
    void ConfigureServices(IServiceCollection services, IConfiguration configuration);
}

/// <summary>
/// Abstraction for UTC time to keep services and tests deterministic.
/// </summary>
public interface IDateTimeProvider
{
    DateTime UtcNow { get; }
}

/// <summary>
/// Exposes the authenticated user identity from the current HTTP context.
/// </summary>
public interface ICurrentUserService
{
    int? UserId { get; }
    string? Email { get; }
    string? FullName { get; }
    bool IsAuthenticated { get; }
    IReadOnlyCollection<string> GlobalRoles { get; }
    bool IsInGlobalRole(string role);
}

/// <summary>
/// Backend-verified organization membership summary projected to auth responses.
/// </summary>
public sealed record OrganizationMembershipInfo(
    int IdOrganizacion,
    string Nombre,
    string EstadoRevision,
    string Rol,
    DateTime FechaUnionUtc);

/// <summary>
/// Authorizes and resolves active organization context directly from SQL Server.
/// Never trusts client-supplied roles.
/// </summary>
public interface IOrganizationAccessService
{
    Task<IReadOnlyList<OrganizationMembershipInfo>> GetUserMembershipsAsync(
        int userId,
        CancellationToken cancellationToken = default);

    Task<OrganizationMembershipInfo?> ResolveActiveOrganizationAsync(
        int userId,
        int? requestedOrganizationId,
        bool isPlatformAdmin,
        CancellationToken cancellationToken = default);

    Task<bool> HasOrganizationAccessAsync(
        int userId,
        int organizationId,
        IReadOnlyCollection<string> allowedOrganizationRoles,
        CancellationToken cancellationToken = default);

    Task EnsureOrganizationAccessAsync(
        int userId,
        int organizationId,
        IReadOnlyCollection<string> allowedOrganizationRoles,
        CancellationToken cancellationToken = default);
}
