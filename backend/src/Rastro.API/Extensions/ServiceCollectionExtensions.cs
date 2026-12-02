using System.Reflection;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Rastro.API.Configuration;
using Rastro.API.Infrastructure.Authentication;
using Rastro.API.Infrastructure.Health;
using Rastro.API.Infrastructure.Identity;
using Rastro.API.Infrastructure.Persistence;
using Rastro.API.Shared.Constants;
using Rastro.API.Shared.Interfaces;

namespace Rastro.API.Extensions;

public static class ServiceCollectionExtensions
{
    public const string CorsPolicyName = "DefaultCorsPolicy";

    public static IServiceCollection AddRastroInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddHttpContextAccessor();

        services.AddOptions<JwtOptions>()
            .BindConfiguration(JwtOptions.SectionName)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddOptions<CorsOptions>()
            .BindConfiguration(CorsOptions.SectionName);

        AddDatabase(services, configuration);
        AddIdentityAndAuthentication(services, configuration);
        AddAuthorizationPolicies(services);
        AddCorsConfiguration(services, configuration);
        AddApiControllers(services);
        AddSwaggerDocumentation(services);

        services.AddSingleton<IDateTimeProvider, SystemDateTimeProvider>();
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddScoped<IOrganizationAccessService, OrganizationAccessService>();
        services.AddScoped<IJwtTokenService, JwtTokenService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IHealthCheckService, HealthCheckService>();

        return services;
    }

    public static IServiceCollection AddRastroModules(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var installerType = typeof(IModuleInstaller);
        var installers = Assembly.GetExecutingAssembly()
            .GetTypes()
            .Where(t => installerType.IsAssignableFrom(t) && t is { IsInterface: false, IsAbstract: false })
            .OrderBy(t => t.FullName, StringComparer.Ordinal);

        foreach (var type in installers)
        {
            if (Activator.CreateInstance(type) is IModuleInstaller installer)
            {
                installer.ConfigureServices(services, configuration);
            }
        }

        return services;
    }

    private static void AddDatabase(IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>((serviceProvider, options) =>
        {
            var resolvedConfig = serviceProvider.GetRequiredService<IConfiguration>();
            var connectionString = resolvedConfig.GetConnectionString("DefaultConnection")
                                   ?? configuration.GetConnectionString("DefaultConnection");

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException(
                    "ConnectionStrings:DefaultConnection no está configurada. Revisa appsettings.Development.json, User Secrets o variables de entorno.");
            }

            options.UseSqlServer(connectionString, sqlOptions =>
            {
                sqlOptions.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName);
                sqlOptions.EnableRetryOnFailure(
                    maxRetryCount: 3,
                    maxRetryDelay: TimeSpan.FromSeconds(5),
                    errorNumbersToAdd: null);
            });
        });
    }

    private static void AddIdentityAndAuthentication(
        IServiceCollection services,
        IConfiguration configuration)
    {
        // AddIdentityCore avoids overriding default JWT Bearer scheme with Cookie redirects.
        services.AddIdentityCore<ApplicationUser>(options =>
            {
                options.User.RequireUniqueEmail = true;
                options.Password.RequiredLength = 8;
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = false;
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
            })
            .AddRoles<ApplicationRole>()
            .AddEntityFrameworkStores<AppDbContext>()
            .AddSignInManager()
            .AddDefaultTokenProviders();

        services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer();

        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<Microsoft.Extensions.Options.IOptions<JwtOptions>>((options, jwtOptionsAccessor) =>
            {
                var jwt = jwtOptionsAccessor.Value;

                options.RequireHttpsMetadata = false;
                options.SaveToken = false;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwt.Issuer,
                    ValidateAudience = true,
                    ValidAudience = jwt.Audience,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.FromSeconds(30)
                };

                options.Events = new JwtBearerEvents
                {
                    OnChallenge = async context =>
                    {
                        context.HandleResponse();
                        if (context.Response.HasStarted) return;

                        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                        await context.Response.WriteAsJsonAsync(
                            new ProblemDetails
                            {
                                Status = StatusCodes.Status401Unauthorized,
                                Title = "No autorizado",
                                Detail = "Debes proporcionar un token JWT válido para acceder a este recurso.",
                                Instance = context.Request.Path
                            },
                            options: null,
                            contentType: "application/problem+json",
                            cancellationToken: context.HttpContext.RequestAborted);
                    },
                    OnForbidden = async context =>
                    {
                        if (context.Response.HasStarted) return;

                        context.Response.StatusCode = StatusCodes.Status403Forbidden;
                        await context.Response.WriteAsJsonAsync(
                            new ProblemDetails
                            {
                                Status = StatusCodes.Status403Forbidden,
                                Title = "Acceso denegado",
                                Detail = "No tienes permisos suficientes para acceder a este recurso.",
                                Instance = context.Request.Path
                            },
                            options: null,
                            contentType: "application/problem+json",
                            cancellationToken: context.HttpContext.RequestAborted);
                    }
                };
            });
    }

    private static void AddAuthorizationPolicies(IServiceCollection services)
    {
        services.AddAuthorizationBuilder()
            .AddPolicy(Policies.RequirePlatformAdmin, policy => policy.RequireRole(Roles.PlatformAdmin))
            .AddPolicy(Policies.RequireCitizen, policy => policy.RequireRole(Roles.Citizen));
    }

    private static void AddCorsConfiguration(IServiceCollection services, IConfiguration configuration)
    {
        var allowedOrigins = configuration
            .GetSection($"{CorsOptions.SectionName}:AllowedOrigins")
            .Get<string[]>() ?? [];

        services.AddCors(options =>
        {
            options.AddPolicy(CorsPolicyName, policy =>
            {
                if (allowedOrigins.Length > 0)
                {
                    policy.WithOrigins(allowedOrigins)
                        .AllowAnyHeader()
                        .AllowAnyMethod();
                }
            });
        });
    }

    private static void AddApiControllers(IServiceCollection services)
    {
        services.AddControllers()
            .ConfigureApiBehaviorOptions(options =>
            {
                options.InvalidModelStateResponseFactory = context =>
                {
                    var problemDetails = new ValidationProblemDetails(context.ModelState)
                    {
                        Status = StatusCodes.Status400BadRequest,
                        Title = "Error de validación",
                        Detail = "Uno o más campos de la solicitud no son válidos.",
                        Instance = context.HttpContext.Request.Path
                    };

                    return new BadRequestObjectResult(problemDetails)
                    {
                        ContentTypes = { "application/problem+json" }
                    };
                };
            });
    }

    private static void AddSwaggerDocumentation(IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "RASTRO API",
                Version = "v1",
                Description = "API REST del monolito modular RASTRO para rescate y conservación de fauna silvestre."
            });

            options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header,
                Description = "Ingresa el token JWT obtenido en /api/v1/auth/login."
            });

            options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference("Bearer", document)] = []
            });
        });
    }
}
