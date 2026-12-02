# Base de Datos y Migraciones — RASTRO

## 1. Motor y conexión centralizada

- **Motor**: Microsoft SQL Server (`.\SQLEXPRESS` en desarrollo local).
- **Base de datos**: **`RASTRO_DB`**.
- **DbContext único**: `AppDbContext` en [`src/Rastro.API/Infrastructure/Persistence/AppDbContext.cs`](../src/Rastro.API/Infrastructure/Persistence/AppDbContext.cs).

Ningún módulo debe crear un `DbContext` secundario ni abrir conexiones independientes (`SqlConnection`) hacia SQL Server.

### Cadena de conexión en desarrollo
En [`src/Rastro.API/appsettings.Development.json`](../src/Rastro.API/appsettings.Development.json):

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=.\\SQLEXPRESS;Database=RASTRO_DB;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True;"
}
```

> **Nota de seguridad**: `TrustServerCertificate=True` se utiliza **exclusivamente** para desarrollo local. En entornos productivos debe omitirse o usarse `Encrypt=True;TrustServerCertificate=False` con certificado válido y credenciales administradas mediante variables de entorno (`ConnectionStrings__DefaultConnection`).

### Resiliencia
`AddDatabase` en [`ServiceCollectionExtensions.cs`](../src/Rastro.API/Extensions/ServiceCollectionExtensions.cs) habilita `EnableRetryOnFailure(maxRetryCount: 3, maxRetryDelay: 5s)` para tolerar fallos transitorios de red en SQL Server.

---

## 2. Mapeo explícito de tablas compartidas (Fluent API)

Todas las tablas de ASP.NET Core Identity y las tablas compartidas de organización están mapeadas explícitamente mediante Fluent API en [`IdentityAndOrganizationConfigurations.cs`](../src/Rastro.API/Infrastructure/Persistence/Configurations/IdentityAndOrganizationConfigurations.cs):

| Entidad C# | Tabla SQL Server | Propósito |
|---|---|---|
| `ApplicationUser` | `Users` | Identidad base de usuarios (sin columnas `Role` ni `OrganizationId`) |
| `ApplicationRole` | `Roles` | Roles globales (`administradorPlataforma`, `ciudadano`) |
| `IdentityUserRole<int>` | `UserRoles` | Relación usuario ↔ rol global |
| `IdentityUserClaim<int>` | `UserClaims` | Claims asociados a usuarios |
| `IdentityUserLogin<int>` | `UserLogins` | Proveedores externos de inicio de sesión |
| `IdentityUserToken<int>` | `UserTokens` | Tokens de identidad |
| `IdentityRoleClaim<int>` | `RoleClaims` | Claims asociados a roles |
| `Organization` | `Organizations` | Entidad ancla mínima para FK multi-organización |
| `OrganizationMember` | `OrganizationMembers` | Membresía y rol del usuario dentro de una organización |

---

## 3. Convenciones de diseño de entidades

1. **Claves primarias**: `int` autoincremental (`IDENTITY(1,1)`), heredando de `BaseEntity` o `AuditableEntity` en [`BaseEntity.cs`](../src/Rastro.API/Shared/Persistence/BaseEntity.cs).
2. **Tablas y columnas**: nombres en PascalCase en inglés para el esquema SQL (`Organizations`, `OrganizationMembers`, `CreatedAtUtc`).
3. **Strings**: definir siempre `HasMaxLength(...)` explícito para evitar columnas `nvarchar(max)` innecesarias.
4. **Fechas**: almacenar siempre en UTC usando `datetime2` y sufijo `Utc` (`CreatedAtUtc`, `UpdatedAtUtc`, `JoinedAtUtc`).
5. **Claves foráneas**: usar `DeleteBehavior.Restrict` en relaciones entre entidades de dominio para prevenir errores de múltiples rutas de borrado en cascada en SQL Server.
6. **Índices y restricciones**: índices únicos explícitos donde corresponda (por ejemplo, `Organizations.Email` y el índice compuesto `(UserId, OrganizationId)` en `OrganizationMembers`).

---

## 4. Acceso a datos desde los módulos sin conflictos

Para evitar que los cinco integrantes editen `AppDbContext.cs` simultáneamente:
- `AppDbContext` ejecuta `builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);`.
- Cada módulo coloca sus clases `IEntityTypeConfiguration<T>` en `Modules/<Modulo>/Persistence/Configurations/`.
- Los servicios del módulo consultan y persisten usando `_dbContext.Set<MiEntidad>()` en lugar de agregar propiedades `DbSet<T>` en `AppDbContext.cs`.

---

## 5. Flujo colaborativo de migraciones (Git + SQL Server)

Las migraciones se almacenan en `src/Rastro.API/Infrastructure/Persistence/Migrations/` y se versionan en Git.

### Comandos básicos (desde `backend/`)

```powershell
# Restaurar herramienta local dotnet-ef (una sola vez por máquina)
dotnet tool restore

# Ver estado de migraciones pendientes/aplicadas
dotnet ef migrations list --project src/Rastro.API

# Crear una nueva migración con prefijo de módulo
dotnet ef migrations add Animals_AddSpeciesAndAnimals --project src/Rastro.API --output-dir Infrastructure/Persistence/Migrations

# Aplicar migraciones a la BD local (.\SQLEXPRESS / RASTRO_DB)
dotnet ef database update --project src/Rastro.API
```

### Reglas del equipo para evitar colisiones
1. Cada integrante trabaja contra **su propia instancia local** de `RASTRO_DB` (no sobre una BD compartida modificada a mano).
2. Antes de ejecutar `dotnet ef migrations add`, actualiza tu rama con `develop`:
   ```powershell
   git fetch origin
   git merge origin/develop
   dotnet ef database update --project src/Rastro.API
   ```
   Esto garantiza que `AppDbContextModelSnapshot.cs` esté actualizado y evita ramas divergentes de migraciones.
3. Nombra siempre tu migración con el prefijo del módulo: `<Modulo>_<Cambio>` (ej. `Organizations_AddCampaigns`).
4. Nunca modifiques tablas compartidas (`Users`, `Roles`, `Organizations`, `OrganizationMembers`) sin coordinación previa con todo el equipo.
5. Si dos Pull Requests generan migraciones simultáneas sobre `develop`, el segundo PR debe actualizarse desde `develop`, revertir su última migración local (`dotnet ef migrations remove --project src/Rastro.API`) y regenerarla sobre el snapshot actualizado de `develop`.
