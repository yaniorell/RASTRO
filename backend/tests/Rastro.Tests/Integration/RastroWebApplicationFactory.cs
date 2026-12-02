using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Rastro.API.Infrastructure.Persistence;
using Rastro.API.Infrastructure.Persistence.Seeders;

namespace Rastro.Tests.Integration;

public sealed class RastroWebApplicationFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    public const string DefaultTestConnectionString =
        "Server=.\\SQLEXPRESS;Database=RASTRO_DB_Test;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True;";

    public static string TestConnectionString =>
        Environment.GetEnvironmentVariable("RASTRO_TEST_CONNECTION_STRING") ?? DefaultTestConnectionString;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");

        builder.UseSetting("ConnectionStrings:DefaultConnection", TestConnectionString);
        builder.UseSetting("Jwt:Issuer", "Rastro.IntegrationTests");
        builder.UseSetting("Jwt:Audience", "Rastro.IntegrationTests");
        builder.UseSetting("Jwt:Key", "integration-test-jwt-signing-key-min-32-bytes!!");
        builder.UseSetting("Jwt:ExpirationMinutes", "60");
        builder.UseSetting("Cors:AllowedOrigins:0", "http://localhost:5173");

        builder.ConfigureAppConfiguration((_, config) =>
        {
            config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:DefaultConnection"] = TestConnectionString,
                ["Jwt:Issuer"] = "Rastro.IntegrationTests",
                ["Jwt:Audience"] = "Rastro.IntegrationTests",
                ["Jwt:Key"] = "integration-test-jwt-signing-key-min-32-bytes!!",
                ["Jwt:ExpirationMinutes"] = "60",
                ["Cors:AllowedOrigins:0"] = "http://localhost:5173"
            });
        });
    }

    public async Task InitializeAsync()
    {
        using var scope = Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        await dbContext.Database.EnsureDeletedAsync();
        await dbContext.Database.MigrateAsync();
        await IdentitySeeder.SeedGlobalRolesAsync(Services);
    }

    public new async Task DisposeAsync()
    {
        using var scope = Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await dbContext.Database.EnsureDeletedAsync();
        await base.DisposeAsync();
    }
}
