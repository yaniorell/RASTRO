# Autenticación, Roles y Autorización — RASTRO

## 1. Diseño de identidad y roles (fuente única sin contradicciones)

El sistema separa estrictamente los **roles globales** de los **roles organizacionales** para evitar duplicidades o conflictos de permisos:

| Rol (`Shared/Constants/Roles.cs`) | Ámbito | Almacenamiento oficial en BD | Propósito |
|---|---|---|---|
| `administradorPlataforma` | Global | Identity `UserRoles` | Supervisión global de la plataforma y organizaciones |
| `ciudadano` | Global | Identity `UserRoles` | Usuario público registrado (reportes, voluntariado) |
| `administradorOrganizacion` | Organizacional | `OrganizationMembers.Role` | Gestión interna de su organización |
| `veterinario` | Organizacional | `OrganizationMembers.Role` | Registros clínicos, diagnósticos y tratamientos |
| `cuidador` | Organizacional | `OrganizationMembers.Role` | Alimentación, recintos y cuidado diario |

### Reglas clave
- `ApplicationUser` (`Users`) **no tiene** columna `Role` ni columna `OrganizationId`.
- Un usuario puede pertenecer a **cero, una o múltiples organizaciones** a través de `OrganizationMembers`, con un rol distinto en cada una.
- En el registro público (`POST /api/v1/auth/register`), el backend asigna **únicamente** el rol global `ciudadano`. Ningún parámetro enviado por el cliente puede otorgar otros roles.

---

## 2. Flujo JWT Bearer

Implementado en [`JwtTokenService.cs`](../src/Rastro.API/Infrastructure/Authentication/JwtTokenService.cs) y [`AuthService.cs`](../src/Rastro.API/Infrastructure/Authentication/AuthService.cs):

- Algoritmo: `HMAC-SHA256` (`HS256`).
- Clave de firma (`Jwt:Key`): leída únicamente desde configuración segura (**User Secrets** en desarrollo o variable de entorno `Jwt__Key`), mínimo 32 caracteres. No existen claves fijas de respaldo en el código.
- Claims emitidos en el token:
  - `sub` / `NameIdentifier`: `Id` numérico del usuario.
  - `email`: correo del usuario.
  - `name`: nombre completo.
  - `jti`: identificador único del token.
  - `role`: roles **globales** del usuario (`administradorPlataforma`, `ciudadano`).
- Los roles organizacionales **no** se aceptan como claims globales planos ni desde el frontend; se verifican contra `OrganizationMembers` en SQL Server.

---

## 3. Endpoints base de autenticación (`/api/v1/auth`)

Controlador: [`AuthController.cs`](../src/Rastro.API/Controllers/AuthController.cs).

| Método | Ruta | Acceso | Descripción |
|---|---|---|---|
| `POST` | `/api/v1/auth/register` | Público | Crea usuario activo con rol global `ciudadano` y devuelve JWT + perfil |
| `POST` | `/api/v1/auth/login` | Público | Valida credenciales (con bloqueo tras 5 intentos fallidos) y devuelve JWT + perfil |
| `GET` | `/api/v1/auth/me` | Autenticado (`[Authorize]`) | Devuelve perfil del usuario, roles globales, lista de organizaciones y organización activa |

---

## 4. Criterio determinista de organización activa y proyección en `/api/v1/auth/me`

El endpoint `GET /api/v1/auth/me` (y `POST /api/v1/auth/login`) resuelve la organización activa de forma determinista mediante [`OrganizationAccessService.cs`](../src/Rastro.API/Infrastructure/Identity/OrganizationAccessService.cs):

1. **Si el cliente envía `organizationId`** (query `?organizationId=2`, body en login `idOrganizacion`, o cabecera `X-Organization-Id: 2`):
   - El backend valida que el usuario tenga una membresía activa (`OrganizationMembers.IsActive = true` y `Organizations.IsActive = true`) en **esa** organización.
   - Si no pertenece a ella (y no es `administradorPlataforma`), responde **`403 Forbidden`** (`ProblemDetails`). Nunca cae silenciosamente a otra organización.
2. **Si el cliente NO envía `organizationId`**:
   - Selecciona de forma determinista la primera membresía activa ordenada por **`JoinedAtUtc ASC, OrganizationId ASC`**.
   - Si el usuario no tiene membresías activas, `idOrganizacion` es `null`.

### Proyección JSON de compatibilidad con `frontend/src/types/domain.ts`

```json
{
  "idUsuario": 1,
  "nombre": "Dra. Sofía Prado",
  "correo": "sofia@rastro.org",
  "fotoUrl": null,
  "rol": "veterinario",
  "idOrganizacion": 1,
  "rolesGlobales": ["ciudadano"],
  "organizaciones": [
    {
      "idOrganizacion": 1,
      "nombre": "Refugio Piloto Uno",
      "estadoRevision": "aprobada",
      "rol": "veterinario"
    }
  ]
}
```

- Regla de resolución de `rol`:
  1. Si tiene rol global `administradorPlataforma` → `"administradorPlataforma"`.
  2. Si tiene una organización activa resuelta → el `rol` de su membresía en esa organización.
  3. En caso contrario → `"ciudadano"`.

---

## 5. Protección de endpoints en módulos

### Endpoints de alcance global
Usa atributos estándar con las constantes de [`Roles.cs`](../src/Rastro.API/Shared/Constants/Roles.cs) o políticas de [`ApiRoutes.cs`](../src/Rastro.API/Shared/Constants/ApiRoutes.cs):

```csharp
[Authorize(Policy = Policies.RequirePlatformAdmin)]
```

### Endpoints pertenecientes a una organización
Usa [`RequireOrganizationRoleAttribute`](../src/Rastro.API/Infrastructure/Identity/RequireOrganizationRoleAttribute.cs) o inyecta `IOrganizationAccessService`:

```csharp
[HttpGet("organizations/{organizationId:int}/animals")]
[Authorize]
[RequireOrganizationRole(Roles.OrganizationAdmin, Roles.Veterinarian, Roles.Caregiver)]
public async Task<IActionResult> ListAnimals(int organizationId) { ... }
```

`RequireOrganizationRoleAttribute`:
- Permite paso si el usuario es `administradorPlataforma`.
- Para cualquier otro usuario, exige `organizationId` (ruta `organizationId`/`idOrganizacion`, query o cabecera `X-Organization-Id`) y valida su membresía activa y rol en SQL Server.

---

## 6. Consideraciones de seguridad

- Contraseñas hasheadas con PBKDF2 nativo de ASP.NET Core Identity (mínimo 8 caracteres, mayúscula, minúscula y dígito).
- Bloqueo temporal de cuenta (`Lockout`) tras 5 intentos fallidos por 15 minutos.
- No se filtran trazas internas en producción (`GlobalExceptionMiddleware`).
- No confíes nunca en campos `rol` o `idOrganizacion` enviados en el cuerpo de una petición sin verificar la membresía en backend.
