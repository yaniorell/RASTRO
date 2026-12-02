# RASTRO — Backend API

Plantilla base del backend de **RASTRO**, plataforma web colaborativa para el rescate, protección y conservación de fauna silvestre. Construida con **C#**, **ASP.NET Core Web API (.NET 10 LTS)**, **Entity Framework Core**, **Microsoft SQL Server**, **ASP.NET Core Identity** y **JWT Bearer** bajo una arquitectura de **monolito modular**.

> Este proyecto contiene únicamente la infraestructura compartida de la API. Los cinco módulos funcionales (`Organizations`, `Citizens`, `Animals`, `AnimalCare`, `Rehabilitation`) se encuentran preparados como puntos de extensión independientes.

---

## Tecnologías utilizadas

| Componente | Tecnología |
|---|---|
| Lenguaje y SDK | C# / .NET 10.0 LTS |
| API REST | ASP.NET Core Web API |
| ORM y Migraciones | Entity Framework Core 10 (`SqlServer`, `Design`) |
| Base de datos | Microsoft SQL Server |
| Gestión de usuarios y roles | ASP.NET Core Identity (`EntityFrameworkCore`) |
| Autenticación | JWT Bearer (`HS256`) |
| Documentación OpenAPI | Swashbuckle.AspNetCore (Swagger UI) |
| Pruebas automatizadas | xUnit + `Microsoft.AspNetCore.Mvc.Testing` |

---

## Requisitos de instalación

- **.NET SDK 10.0** (`dotnet --info`)
- **Microsoft SQL Server** (en desarrollo local se utiliza la instancia `.\SQLEXPRESS` con autenticación de Windows)
- Herramientas locales de EF Core (incluidas en el manifiesto `dotnet-tools.json` dentro de `backend/`)

---

## Configuración del entorno

ASP.NET Core **no carga archivos `.env` automáticamente**. El backend utiliza exclusivamente los mecanismos nativos de configuración de .NET:

1. [`src/Rastro.API/appsettings.json`](src/Rastro.API/appsettings.json): configuración base sin credenciales ni secretos reales.
2. [`src/Rastro.API/appsettings.Development.json`](src/Rastro.API/appsettings.Development.json): cadena de conexión local hacia `.\SQLEXPRESS` (`RASTRO_DB` con `Trusted_Connection=True;TrustServerCertificate=True` solo para desarrollo local) y CORS para `http://localhost:5173`.
3. **User Secrets** (recomendado en desarrollo) o **Variables de entorno** para secretos como `Jwt:Key`.
4. [`.env.example`](.env.example): referencia documental de las variables de entorno esperadas en despliegues o contenedores.

### Configurar clave JWT local con User Secrets

Desde `backend/src/Rastro.API`:

```powershell
dotnet user-secrets set "Jwt:Key" "REEMPLAZA_CON_UNA_CLAVE_SEGURA_DE_AL_MENOS_32_CARACTERES"
```

O mediante variable de entorno en tu sesión antes de ejecutar:

```powershell
$env:Jwt__Key = "REEMPLAZA_CON_UNA_CLAVE_SEGURA_DE_AL_MENOS_32_CARACTERES"
```

> La API valida `Jwt:Key` (mínimo 32 caracteres) al iniciar y rechazará arrancar si no está configurada.

---

## Restaurar herramientas y aplicar migraciones

Desde la carpeta `backend/`:

```powershell
dotnet restore
dotnet tool restore
dotnet ef database update --project src/Rastro.API
```

Esto crea/actualiza la base de datos **`RASTRO_DB`** en `.\SQLEXPRESS` con las tablas base de Identity (`Users`, `Roles`, `UserRoles`, `UserClaims`, `UserLogins`, `UserTokens`, `RoleClaims`), `Organizations` y `OrganizationMembers`.

---

## Ejecución de la API

Desde `backend/src/Rastro.API`:

```powershell
dotnet run --launch-profile http
```

- URL base local: `http://localhost:5000` (coincide con `VITE_API_URL` en `frontend/.env.example`).
- Health check: `GET http://localhost:5000/api/v1/health`
- Swagger UI (entorno `Development`): `http://localhost:5000/swagger`

---

## Ejecución de pruebas

Desde `backend/`:

```powershell
dotnet test
```

> Las pruebas de integración (`RastroWebApplicationFactory`) se ejecutan contra una base de datos de pruebas aislada (`RASTRO_DB_Test` en `.\SQLEXPRESS`, configurable con `RASTRO_TEST_CONNECTION_STRING`).

---

## Documentación técnica

- [Arquitectura del backend](docs/ARCHITECTURE.md)
- [Base de datos y migraciones](docs/DATABASE.md)
- [Autenticación, roles y autorización](docs/AUTHENTICATION.md)
- [Guía de integración de módulos](docs/MODULE_INTEGRATION.md)
- [Guía de contribución y Git](docs/CONTRIBUTING.md)
