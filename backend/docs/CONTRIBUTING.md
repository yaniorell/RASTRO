# Guía de Contribución y Trabajo Colaborativo — Backend RASTRO

## 1. Estrategia de ramas Git

```text
main                         ← Entregas estables
develop                      ← Rama de integración del equipo
feature/organizaciones       ← Módulo Organizations
feature/ciudadanos           ← Módulo Citizens
feature/animales             ← Módulo Animals
feature/atencion-animal      ← Módulo AnimalCare
feature/rehabilitacion       ← Módulo Rehabilitation
```

### Flujo diario recomendado

```powershell
# Traer cambios integrados en develop a tu rama
git fetch origin
git switch feature/<tu-modulo>
git merge origin/develop
```

Después de traer `develop`, recuerda aplicar nuevas migraciones en tu SQL Server local:

```powershell
cd backend
dotnet tool restore
dotnet ef database update --project src/Rastro.API
```

---

## 2. Archivos compartidos que requieren coordinación

Para evitar conflictos de merge, **no modifiques sin coordinar con el equipo**:
- `backend/src/Rastro.API/Program.cs`
- `backend/src/Rastro.API/Extensions/`
- `backend/src/Rastro.API/Infrastructure/` (`AppDbContext.cs`, entidades de Identity/Organization, `JwtTokenService`, `AuthController`)
- `backend/src/Rastro.API/Shared/`
- `backend/src/Rastro.API/appsettings*.json`
- `backend/src/Rastro.API/Rastro.API.csproj` (nuevos paquetes NuGet)

Trabaja normalmente dentro de `backend/src/Rastro.API/Modules/<TuModulo>/` y `backend/tests/Rastro.Tests/`.

---

## 3. Convenciones de commits y Pull Requests

Usa commits claros con el nombre de tu módulo en el scope:

```text
feat(animals): agregar entidad Animal y configuración EF Core
fix(citizens): validar formato de coordenadas en reportes
test(animal-care): pruebas de autorización para veterinarios
```

### Lista de verificación antes de abrir un Pull Request hacia `develop`
- [ ] Ejecuté `git merge origin/develop` y resolví conflictos localmente.
- [ ] `dotnet build` termina con `0` errores y `0` advertencias nuevas.
- [ ] `dotnet test` pasa completamente contra `.\SQLEXPRESS`.
- [ ] Si agregué entidades, generé su migración EF Core después de actualizar desde `develop`.
- [ ] No incluí credenciales, cadenas de conexión privadas ni claves `Jwt:Key` en el commit.
- [ ] No modifiqué archivos de otros módulos ni del `frontend/` sin coordinación previa.
