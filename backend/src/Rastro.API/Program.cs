using Rastro.API.Extensions;
using Rastro.API.Infrastructure.Persistence.Seeders;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRastroInfrastructure(builder.Configuration);
builder.Services.AddRastroModules(builder.Configuration);

var app = builder.Build();

await IdentitySeeder.SeedGlobalRolesAsync(app.Services);

app.UseRastroPipeline();

app.Run();

public partial class Program;
