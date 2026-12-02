using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Rastro.API.Infrastructure.Authentication;
using Rastro.API.Infrastructure.Health;
using Rastro.API.Infrastructure.Identity;
using Rastro.API.Infrastructure.Persistence;
using Rastro.API.Shared.Constants;
using Rastro.API.Shared.Exceptions;
using Rastro.API.Shared.Interfaces;

namespace Rastro.Tests.Integration;

public sealed class InfrastructureEndpointsTests(RastroWebApplicationFactory factory)
    : IClassFixture<RastroWebApplicationFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task GetHealth_ShouldReturnHealthyApiAndSqlServer()
    {
        var response = await _client.GetAsync("/api/v1/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var health = await response.Content.ReadFromJsonAsync<HealthStatusResponse>();
        Assert.NotNull(health);
        Assert.Equal("Healthy", health.Status);
        Assert.Equal("Healthy", health.Api.Status);
        Assert.Equal("Healthy", health.Database.Status);
        Assert.Equal("SqlServer", health.Database.Provider);
    }

    [Fact]
    public async Task GetSwaggerJson_ShouldContainHealthAndAuthEndpoints()
    {
        var response = await _client.GetAsync("/swagger/v1/swagger.json");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var json = await response.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(json);
        var paths = doc.RootElement.GetProperty("paths");

        Assert.True(paths.TryGetProperty("/api/v1/health", out _));
        Assert.True(paths.TryGetProperty("/api/v1/auth/login", out _));
        Assert.True(paths.TryGetProperty("/api/v1/auth/register", out _));
        Assert.True(paths.TryGetProperty("/api/v1/auth/me", out _));
    }

    [Fact]
    public async Task AuthMe_WithoutToken_ShouldReturn401ProblemDetails()
    {
        var response = await _client.GetAsync("/api/v1/auth/me");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.NotNull(problem);
        Assert.Equal(401, problem.Status);
    }

    [Fact]
    public async Task RegisterAndLogin_ShouldAssignCitizenRoleAndRejectDuplicates()
    {
        var email = $"ciudadano.{Guid.NewGuid():N}@rastro.test";
        var registerPayload = new RegisterRequest
        {
            Nombre = "Carlos Rojas",
            Correo = email,
            Password = "Password123"
        };

        var registerResponse = await _client.PostAsJsonAsync("/api/v1/auth/register", registerPayload);
        Assert.Equal(HttpStatusCode.Created, registerResponse.StatusCode);

        var auth = await registerResponse.Content.ReadFromJsonAsync<AuthResponse>();
        Assert.NotNull(auth);
        Assert.False(string.IsNullOrWhiteSpace(auth.AccessToken));
        Assert.Equal(Roles.Citizen, auth.Usuario.Rol);
        Assert.Null(auth.Usuario.IdOrganizacion);
        Assert.Contains(Roles.Citizen, auth.Usuario.RolesGlobales);
        Assert.Empty(auth.Usuario.Organizaciones);

        // Duplicate email -> 409 Conflict
        var duplicateResponse = await _client.PostAsJsonAsync("/api/v1/auth/register", registerPayload);
        Assert.Equal(HttpStatusCode.Conflict, duplicateResponse.StatusCode);

        // Login with registered credentials
        var loginResponse = await _client.PostAsJsonAsync("/api/v1/auth/login", new LoginRequest
        {
            Correo = email,
            Password = "Password123"
        });
        Assert.Equal(HttpStatusCode.OK, loginResponse.StatusCode);
    }

    [Fact]
    public async Task MultiOrganizationUser_ShouldResolveDeterministicallyAndEnforceMembership()
    {
        using var scope = factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var orgAccess = scope.ServiceProvider.GetRequiredService<IOrganizationAccessService>();

        var org1 = new Organization
        {
            Name = "Refugio Piloto Uno",
            Email = $"org1.{Guid.NewGuid():N}@rastro.test",
            ReviewStatus = "aprobada",
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow
        };
        var org2 = new Organization
        {
            Name = "Refugio Piloto Dos",
            Email = $"org2.{Guid.NewGuid():N}@rastro.test",
            ReviewStatus = "aprobada",
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow
        };
        var org3 = new Organization
        {
            Name = "Refugio Ajeno",
            Email = $"org3.{Guid.NewGuid():N}@rastro.test",
            ReviewStatus = "aprobada",
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow
        };
        dbContext.Organizations.AddRange(org1, org2, org3);
        await dbContext.SaveChangesAsync();

        var userEmail = $"vet.{Guid.NewGuid():N}@rastro.test";
        var user = new ApplicationUser
        {
            UserName = userEmail,
            Email = userEmail,
            FullName = "Dra. Sofía Prado",
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow
        };
        var created = await userManager.CreateAsync(user, "VetPass123");
        Assert.True(created.Succeeded);
        await userManager.AddToRoleAsync(user, Roles.Citizen);

        // Joined org1 earlier as Veterinarian, org2 later as OrganizationAdmin
        dbContext.OrganizationMembers.AddRange(
            new OrganizationMember
            {
                UserId = user.Id,
                OrganizationId = org1.Id,
                Role = Roles.Veterinarian,
                IsActive = true,
                JoinedAtUtc = new DateTime(2026, 1, 10, 0, 0, 0, DateTimeKind.Utc)
            },
            new OrganizationMember
            {
                UserId = user.Id,
                OrganizationId = org2.Id,
                Role = Roles.OrganizationAdmin,
                IsActive = true,
                JoinedAtUtc = new DateTime(2026, 2, 10, 0, 0, 0, DateTimeKind.Utc)
            });
        await dbContext.SaveChangesAsync();

        var loginResp = await _client.PostAsJsonAsync("/api/v1/auth/login", new LoginRequest
        {
            Correo = userEmail,
            Password = "VetPass123"
        });
        Assert.Equal(HttpStatusCode.OK, loginResp.StatusCode);
        var loginAuth = await loginResp.Content.ReadFromJsonAsync<AuthResponse>();
        Assert.NotNull(loginAuth);

        using var authedClient = factory.CreateClient();
        authedClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", loginAuth.AccessToken);

        // 1. Without organizationId: deterministic selection picks earliest membership (org1)
        var defaultMe = await authedClient.GetFromJsonAsync<UserProfileResponse>("/api/v1/auth/me");
        Assert.NotNull(defaultMe);
        Assert.Equal(org1.Id, defaultMe.IdOrganizacion);
        Assert.Equal(Roles.Veterinarian, defaultMe.Rol);
        Assert.Equal(2, defaultMe.Organizaciones.Count);

        // 2. Explicit organizationId for org2 returns org2 and OrganizationAdmin role
        var org2Me = await authedClient.GetFromJsonAsync<UserProfileResponse>(
            $"/api/v1/auth/me?organizationId={org2.Id}");
        Assert.NotNull(org2Me);
        Assert.Equal(org2.Id, org2Me.IdOrganizacion);
        Assert.Equal(Roles.OrganizationAdmin, org2Me.Rol);

        // 3. Explicit organizationId for org3 (non-member) -> 403 Forbidden
        var forbiddenResp = await authedClient.GetAsync($"/api/v1/auth/me?organizationId={org3.Id}");
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenResp.StatusCode);

        // 4. Contextual access service isolates roles per organization
        Assert.True(await orgAccess.HasOrganizationAccessAsync(user.Id, org1.Id, [Roles.Veterinarian]));
        Assert.False(await orgAccess.HasOrganizationAccessAsync(user.Id, org1.Id, [Roles.OrganizationAdmin]));
        Assert.True(await orgAccess.HasOrganizationAccessAsync(user.Id, org2.Id, [Roles.OrganizationAdmin]));
        await Assert.ThrowsAsync<ForbiddenException>(() =>
            orgAccess.EnsureOrganizationAccessAsync(user.Id, org3.Id, [Roles.Veterinarian]));
    }
}
