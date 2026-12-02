using Microsoft.AspNetCore.Identity;
using Rastro.API.Infrastructure.Identity;
using Rastro.API.Shared.Constants;
using Rastro.API.Shared.Exceptions;
using Rastro.API.Shared.Interfaces;

namespace Rastro.API.Infrastructure.Authentication;

public interface IAuthService
{
    Task<AuthResponse> RegisterCitizenAsync(RegisterRequest request, CancellationToken cancellationToken = default);
    Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);
    Task<UserProfileResponse> GetCurrentProfileAsync(int userId, int? requestedOrganizationId, CancellationToken cancellationToken = default);
}

public sealed class AuthService(
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager,
    IJwtTokenService jwtTokenService,
    IOrganizationAccessService organizationAccess,
    IDateTimeProvider dateTimeProvider,
    ILogger<AuthService> logger) : IAuthService
{
    public async Task<AuthResponse> RegisterCitizenAsync(
        RegisterRequest request,
        CancellationToken cancellationToken = default)
    {
        var normalizedEmail = request.Correo.Trim().ToLowerInvariant();
        var existingUser = await userManager.FindByEmailAsync(normalizedEmail);
        if (existingUser is not null)
        {
            throw new ConflictException("Ya existe una cuenta registrada con ese correo electrónico.");
        }

        var now = dateTimeProvider.UtcNow;
        var user = new ApplicationUser
        {
            UserName = normalizedEmail,
            Email = normalizedEmail,
            FullName = request.Nombre.Trim(),
            IsActive = true,
            CreatedAtUtc = now
        };

        var createResult = await userManager.CreateAsync(user, request.Password);
        if (!createResult.Succeeded)
        {
            var errors = createResult.Errors
                .GroupBy(e => e.Code)
                .ToDictionary(g => g.Key, g => g.Select(e => e.Description).ToArray());

            throw new AppValidationException(errors, "No se pudo registrar el usuario.");
        }

        // Public registration always assigns exclusively the global Citizen role.
        var roleResult = await userManager.AddToRoleAsync(user, Roles.Citizen);
        if (!roleResult.Succeeded)
        {
            await userManager.DeleteAsync(user);
            throw new InvalidOperationException("No se pudo asignar el rol ciudadano inicial.");
        }

        logger.LogInformation("Nuevo usuario ciudadano registrado con Id {UserId}", user.Id);

        var globalRoles = new[] { Roles.Citizen };
        var (token, expiresAt) = jwtTokenService.GenerateToken(user, globalRoles);
        var profile = await BuildProfileAsync(user, globalRoles, requestedOrganizationId: null, cancellationToken);

        return new AuthResponse(token, "Bearer", expiresAt, profile);
    }

    public async Task<AuthResponse> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default)
    {
        var normalizedEmail = request.Correo.Trim().ToLowerInvariant();
        var user = await userManager.FindByEmailAsync(normalizedEmail);

        if (user is null || !user.IsActive)
        {
            throw new UnauthorizedException("Credenciales inválidas.");
        }

        var signInResult = await signInManager.CheckPasswordSignInAsync(
            user,
            request.Password,
            lockoutOnFailure: true);

        if (signInResult.IsLockedOut)
        {
            logger.LogWarning("Cuenta bloqueada temporalmente por intentos fallidos: {UserId}", user.Id);
            throw new UnauthorizedException("La cuenta está bloqueada temporalmente por múltiples intentos fallidos.");
        }

        if (!signInResult.Succeeded)
        {
            throw new UnauthorizedException("Credenciales inválidas.");
        }

        var globalRoles = (await userManager.GetRolesAsync(user)).ToArray();
        var profile = await BuildProfileAsync(user, globalRoles, request.IdOrganizacion, cancellationToken);
        var (token, expiresAt) = jwtTokenService.GenerateToken(user, globalRoles);

        logger.LogInformation("Inicio de sesión exitoso para usuario {UserId}", user.Id);
        return new AuthResponse(token, "Bearer", expiresAt, profile);
    }

    public async Task<UserProfileResponse> GetCurrentProfileAsync(
        int userId,
        int? requestedOrganizationId,
        CancellationToken cancellationToken = default)
    {
        var user = await userManager.FindByIdAsync(userId.ToString());
        if (user is null || !user.IsActive)
        {
            throw new UnauthorizedException("Usuario no encontrado o inactivo.");
        }

        var globalRoles = (await userManager.GetRolesAsync(user)).ToArray();
        return await BuildProfileAsync(user, globalRoles, requestedOrganizationId, cancellationToken);
    }

    private async Task<UserProfileResponse> BuildProfileAsync(
        ApplicationUser user,
        IReadOnlyList<string> globalRoles,
        int? requestedOrganizationId,
        CancellationToken cancellationToken)
    {
        var isPlatformAdmin = globalRoles.Contains(Roles.PlatformAdmin, StringComparer.Ordinal);
        var memberships = await organizationAccess.GetUserMembershipsAsync(user.Id, cancellationToken);
        var activeMembership = await organizationAccess.ResolveActiveOrganizationAsync(
            user.Id,
            requestedOrganizationId,
            isPlatformAdmin,
            cancellationToken);

        var effectiveRole = ResolveEffectiveRole(globalRoles, activeMembership);

        return UserProfileResponse.FromMembershipInfos(
            user.Id,
            user.FullName,
            user.Email ?? string.Empty,
            user.PhotoUrl,
            globalRoles,
            memberships,
            activeMembership,
            effectiveRole);
    }

    private static string ResolveEffectiveRole(
        IReadOnlyList<string> globalRoles,
        OrganizationMembershipInfo? activeMembership)
    {
        if (globalRoles.Contains(Roles.PlatformAdmin, StringComparer.Ordinal))
        {
            return Roles.PlatformAdmin;
        }

        if (activeMembership is not null)
        {
            return activeMembership.Rol;
        }

        return globalRoles.Contains(Roles.Citizen, StringComparer.Ordinal)
            ? Roles.Citizen
            : globalRoles.FirstOrDefault() ?? Roles.Citizen;
    }
}
