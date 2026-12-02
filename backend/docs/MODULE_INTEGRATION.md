# Guía de Integración de Módulos — RASTRO

Esta guía explica paso a paso cómo cada uno de los cinco integrantes debe desarrollar e integrar su módulo dentro de `backend/src/Rastro.API/Modules/` **sin modificar `Program.cs`, `AppDbContext.cs` ni archivos de otros módulos**.

---

## Mapeo de módulos y ramas

| Módulo | Carpeta backend | Rama Git |
|---|---|---|
| Organizations | `Modules/Organizations/` | `feature/organizaciones` |
| Citizens | `Modules/Citizens/` | `feature/ciudadanos` |
| Animals | `Modules/Animals/` | `feature/animales` |
| AnimalCare | `Modules/AnimalCare/` | `feature/atencion-animal` |
| Rehabilitation | `Modules/Rehabilitation/` | `feature/rehabilitacion` |

---

## Paso 1: Crear la estructura interna de tu módulo

Dentro de `src/Rastro.API/Modules/<TuModulo>/` (donde ya existe `<TuModulo>Module.cs`):

```text
Modules/Animals/
├── AnimalsModule.cs                  # Ya existe: registro DI del módulo
├── Controllers/
│   └── AnimalsController.cs
├── Entities/
│   ├── Species.cs
│   └── Animal.cs
├── DTOs/
│   ├── AnimalDtos.cs
│   └── CreateAnimalRequest.cs
├── Persistence/
│   └── Configurations/
│       └── AnimalConfiguration.cs
└── Services/
    ├── IAnimalService.cs
    └── AnimalService.cs
```

---

## Paso 2: Agregar tus entidades

Hereda de `BaseEntity` o `AuditableEntity` (`Shared/Persistence/BaseEntity.cs`) para mantener claves `int` y timestamps UTC consistentes:

```csharp
using Rastro.API.Shared.Persistence;

namespace Rastro.API.Modules.Animals.Entities;

public sealed class Animal : AuditableEntity
{
    public int OrganizationId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Status { get; set; } = "rescued";
}
```

---

## Paso 3: Incorporar configuraciones de EF Core (sin editar `AppDbContext.cs`)

Crea tu clase `IEntityTypeConfiguration<T>` en `Persistence/Configurations/`. `AppDbContext` la descubrirá automáticamente vía `ApplyConfigurationsFromAssembly`:

```csharp
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rastro.API.Infrastructure.Identity;
using Rastro.API.Modules.Animals.Entities;

namespace Rastro.API.Modules.Animals.Persistence.Configurations;

public sealed class AnimalConfiguration : IEntityTypeConfiguration<Animal>
{
    public void Configure(EntityTypeBuilder<Animal> builder)
    {
        builder.ToTable("Animals");
        builder.HasKey(a => a.Id);

        builder.Property(a => a.Name).IsRequired().HasMaxLength(120);
        builder.Property(a => a.Status).IsRequired().HasMaxLength(40);
        builder.Property(a => a.CreatedAtUtc).HasColumnType("datetime2").HasDefaultValueSql("SYSUTCDATETIME()");

        builder.HasOne<Organization>()
            .WithMany()
            .HasForeignKey(a => a.OrganizationId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
```

---

## Paso 4: Crear DTOs y validaciones

Usa `DataAnnotations` en tus requests (el filtro global `InvalidModelStateResponseFactory` responde automáticamente `400 Bad Request` con `ValidationProblemDetails`). Para listados paginados usa `PaginationQuery` y `PagedResult<T>` de `Shared/Responses/PagedResult.cs`.

---

## Paso 5: Crear servicios usando `AppDbContext.Set<T>()`

Inyecta `AppDbContext` y accede a tus tablas con `dbContext.Set<Animal>()`. Usa las excepciones de `Shared/Exceptions/` (`NotFoundException`, `ForbiddenException`, `ConflictException`) para errores controlados.

---

## Paso 6: Registrar tus servicios en `<TuModulo>Module.cs`

No modifiques `Program.cs`. `ServiceCollectionExtensions.AddRastroModules` descubre automáticamente tu clase `IModuleInstaller`:

```csharp
using Rastro.API.Modules.Animals.Services;
using Rastro.API.Shared.Interfaces;

namespace Rastro.API.Modules.Animals;

public sealed class AnimalsModule : IModuleInstaller
{
    public void ConfigureServices(IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IAnimalService, AnimalService>();
    }
}
```

---

## Paso 7: Crear controladores y definir endpoints (`/api/v1`)

ASP.NET Core detecta automáticamente los `[ApiController]` dentro de `Modules/<TuModulo>/Controllers/`:

```csharp
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Rastro.API.Infrastructure.Identity;
using Rastro.API.Shared.Constants;

namespace Rastro.API.Modules.Animals.Controllers;

[ApiController]
[Route($"{ApiRoutes.Prefix}/organizations/{{organizationId:int}}/animals")]
[Authorize]
public sealed class AnimalsController(IAnimalService animalService) : ControllerBase
{
    [HttpGet]
    [RequireOrganizationRole(Roles.OrganizationAdmin, Roles.Veterinarian, Roles.Caregiver)]
    public async Task<IActionResult> List(int organizationId, CancellationToken ct)
    {
        // Tu lógica aquí
        return Ok();
    }
}
```

> **Nota de integración con el frontend**: los servicios provisionales en `frontend/src/modules/*/services/*.service.ts` apuntan inicialmente a `/api/...`. Cuando implementes los endpoints reales de tu módulo, actualiza la ruta del servicio frontend correspondiente a `/api/v1/...`.

---

## Paso 8: Implementar autorización

- Endpoints públicos (p. ej. landing): `[AllowAnonymous]`.
- Endpoints exclusivos de plataforma: `[Authorize(Policy = Policies.RequirePlatformAdmin)]`.
- Endpoints de organización: `[Authorize]` + `[RequireOrganizationRole(...)]` (o verificación explícita mediante `IOrganizationAccessService`).

---

## Paso 9: Generar migraciones de EF Core

Desde `backend/` (después de traer los últimos cambios de `origin/develop`):

```powershell
dotnet ef migrations add Animals_AddInitialTables --project src/Rastro.API --output-dir Infrastructure/Persistence/Migrations
dotnet ef database update --project src/Rastro.API
```

---

## Paso 10: Agregar pruebas en `Rastro.Tests`

Agrega tus pruebas unitarias en `backend/tests/Rastro.Tests/Unit/<TuModulo>/` y tus pruebas de integración en `backend/tests/Rastro.Tests/Integration/<TuModulo>/` usando `RastroWebApplicationFactory`.

---

## Paso 11: Integrar mediante Pull Request

Verifica `dotnet build` y `dotnet test`, haz merge de `origin/develop` en tu rama y abre un Pull Request hacia `develop`.
