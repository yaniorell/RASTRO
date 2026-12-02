namespace Rastro.API.Shared.Constants;

/// <summary>
/// Shared API route prefixes and policy names.
/// </summary>
public static class ApiRoutes
{
    public const string Prefix = "api/v1";
    public const string OrganizationHeader = "X-Organization-Id";
}

/// <summary>
/// Authorization policy names for global role checks.
/// Contextual organization permissions must use IOrganizationAccessService or RequireOrganizationRoleAttribute.
/// </summary>
public static class Policies
{
    public const string RequirePlatformAdmin = "RequirePlatformAdmin";
    public const string RequireCitizen = "RequireCitizen";
}
