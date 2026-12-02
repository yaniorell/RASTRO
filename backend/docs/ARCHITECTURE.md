# Arquitectura del Backend — RASTRO

## 1. Estilo arquitectónico

El backend implementa un **monolito modular** en una única aplicación ASP.NET Core Web API (`Rastro.API`) acompañada de su proyecto de pruebas (`Rastro.Tests`).

Esta arquitectura se eligió para que cinco desarrolladores trabajen en paralelo sobre una misma solución sin la complejidad operativa de microservicios ni la fragmentación de múltiples proyectos `.csproj` acoplados.

---

## 2. Estructura del proyecto

```text
backend/
├── Rastro.sln
├── dotnet-tools.json                 # Herramienta local dotnet-ef
├── .gitignore
├── .env.example                      # Documentación de variables de entorno
├── README.md
├── docs/                             # Documentación técnica del backend
├── src/
│   └── Rastro.API/
│       ├── Configuration/            # Options tipadas (JwtOptions, CorsOptions)
│       ├── Controllers/              # Controladores transversales (Health, Auth)
│       ├── Extensions/               # Registro de infraestructura, pipeline y módulos
│       ├── Middleware/               # GlobalExceptionMiddleware (RFC 7807 ProblemDetails)
│       ├── Shared/                   # Contratos, excepciones, constantes y paginación
│       ├── Infrastructure/           # EF Core, SQL Server, Identity, JWT, Health
│       └── Modules/                  # Puntos de extensión de los 5 módulos funcionales
│           ├── Organizations/        # OrganizationsModule.cs
│           ├── Citizens/             # CitizensModule.cs
│           ├── Animals/              # AnimalsModule.cs
│           ├── AnimalCare/           # AnimalCareModule.cs
│           └── Rehabilitation/       # RehabilitationModule.cs
└── tests/
    └── Rastro.Tests/
        ├── Unit/                     # Pruebas unitarias aisladas
        └── Integration/              # Pruebas HTTP + SQL Server con WebApplicationFactory
```

---

## 3. Responsabilidades por capa

### `Configuration/`
Opciones fuertemente tipadas vinculadas a `IConfiguration` con validación al arranque (`ValidateDataAnnotations().ValidateOnStart()`).

### `Shared/`
Elementos transversales reutilizables sin dependencias de negocio:
- `Constants/`: `Roles`, `ApiRoutes` (`/api/v1`, `X-Organization-Id`), `Policies`.
- `Exceptions/`: excepciones controladas (`BadRequestException`, `UnauthorizedException`, `ForbiddenException`, `NotFoundException`, `ConflictException`, `AppValidationException`).
- `Interfaces/`: `IModuleInstaller`, `ICurrentUserService`, `IOrganizationAccessService`, `IDateTimeProvider`.
- `Persistence/`: `BaseEntity` e `AuditableEntity` (claves `int` y timestamps UTC).
- `Responses/`: `PagedResult<T>` y `PaginationQuery` compatibles con el contrato `Paginado<T>` del frontend (`items`, `total`, `pagina`, `tamanoPagina`).

### `Infrastructure/`
Implementación concreta de persistencia, seguridad y salud:
- `Persistence/`: `AppDbContext`, configuraciones Fluent API de tablas compartidas, `DesignTimeDbContextFactory`, `Migrations/`, `IdentitySeeder`.
- `Identity/`: `ApplicationUser`, `ApplicationRole`, `Organization`, `OrganizationMember`, `CurrentUserService`, `OrganizationAccessService`, `RequireOrganizationRoleAttribute`.
- `Authentication/`: `JwtTokenService`, `AuthService`, DTOs de autenticación.
- `Health/`: `HealthCheckService` para verificar por separado el estado de la API y la conectividad real hacia SQL Server.

### `Middleware/` y `Extensions/`
- `GlobalExceptionMiddleware`: captura cualquier excepción no controlada o de dominio y responde con `application/problem+json` (`ProblemDetails`) compatible con `frontend/src/services/apiClient.ts`.
- `ServiceCollectionExtensions`: configura SQL Server, `AddIdentityCore`, JWT Bearer, CORS, Swagger/OpenAPI y el descubrimiento automático de módulos (`AddRastroModules`).
- `ApplicationBuilderExtensions`: ordena el pipeline HTTP (`GlobalExceptionMiddleware` → Swagger en desarrollo → CORS → `Authentication` → `Authorization` → `MapControllers`).

---

## 4. Límites y dependencias entre los cinco módulos

| Módulo | Carpeta backend | Responsabilidad futura | Dependencias conocidas |
|---|---|---|---|
| Organizations | `Modules/Organizations` | Gestión de organizaciones, publicaciones, campañas, canales de donación y necesidades | Opera sobre la entidad compartida `Organization` |
| Citizens | `Modules/Citizens` | Perfiles ciudadanos, reportes de animales en peligro, seguimiento y voluntariado | Referencia `Users` y opcionalmente `Organizations` |
| Animals | `Modules/Animals` | Especies, registros e ingresos de animales rescatados | Pertenece a `Organizations`; puede vincularse a un reporte de `Citizens` |
| AnimalCare | `Modules/AnimalCare` | Historial veterinario, diagnósticos, tratamientos, alimentación y recintos | Depende de `Animals` y miembros (`veterinario` / `cuidador`) |
| Rehabilitation | `Modules/Rehabilitation` | Seguimiento de rehabilitación, liberaciones, traslados y destinos finales | Depende de `Animals` y consulta evolución de `AnimalCare` |

### Reglas de aislamiento
1. `Shared/` e `Infrastructure/` **nunca** deben depender de `Modules/*`.
2. Cada módulo registra sus propios servicios en `<Module>Module.cs : IModuleInstaller` sin modificar `Program.cs`.
3. Cada módulo consulta y persiste sus entidades usando `AppDbContext.Set<TEntity>()` sin editar `AppDbContext.cs`.
4. Las configuraciones Fluent API de cada módulo viven en `Modules/<Module>/Persistence/Configurations/` y se detectan automáticamente con `ApplyConfigurationsFromAssembly`.

---

## 5. Convenciones de código y contratos

- **Código C# interno en inglés**: clases, carpetas, propiedades de entidades, servicios, interfaces y tablas SQL (`Users`, `Organizations`, `OrganizationMembers`).
- **Contratos JSON hacia el frontend en `camelCase` español** cuando corresponden a tipos compartidos ya definidos en `frontend/src/types/domain.ts` (por ejemplo: `idUsuario`, `nombre`, `correo`, `rol`, `idOrganizacion`, `items`, `total`, `pagina`, `tamanoPagina`, y los cinco identificadores de rol).
- **Prefijo global de rutas**: `/api/v1`.
- **Errores HTTP**: formato estándar RFC 7807 `ProblemDetails`.
