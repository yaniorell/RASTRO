namespace Rastro.API.Shared.Constants;

/// <summary>
/// Canonical role identifiers across the platform, matching frontend domain types.
/// Global roles live in ASP.NET Core Identity UserRoles; organizational roles live in OrganizationMembers.
/// </summary>
public static class Roles
{
    public const string PlatformAdmin = "administradorPlataforma";
    public const string Citizen = "ciudadano";

    public const string OrganizationAdmin = "administradorOrganizacion";
    public const string Veterinarian = "veterinario";
    public const string Caregiver = "cuidador";

    public static readonly IReadOnlyCollection<string> GlobalRoles =
    [
        PlatformAdmin,
        Citizen
    ];

    public static readonly IReadOnlyCollection<string> OrganizationalRoles =
    [
        OrganizationAdmin,
        Veterinarian,
        Caregiver
    ];

    public static readonly IReadOnlyCollection<string> All =
    [
        PlatformAdmin,
        Citizen,
        OrganizationAdmin,
        Veterinarian,
        Caregiver
    ];

    public static bool IsGlobalRole(string role) =>
        GlobalRoles.Contains(role, StringComparer.Ordinal);

    public static bool IsOrganizationalRole(string role) =>
        OrganizationalRoles.Contains(role, StringComparer.Ordinal);
}
