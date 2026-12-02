# Cómo contribuir a RASTRO

Guía para los 5 integrantes. La idea central: **cada quien trabaja dentro de la
carpeta de su módulo** y reutiliza lo compartido. Si sigues esta guía, nunca
tendrás que editar `App.tsx`, el router ni el Sidebar.

| Módulo | Carpeta | Rama |
|---|---|---|
| 1. Organizaciones y comunidad | `src/modules/organizaciones/` | `feature/organizaciones` |
| 2. Ciudadanos y participación | `src/modules/ciudadanos/` | `feature/ciudadanos` |
| 3. Gestión de animales | `src/modules/animales/` | `feature/animales` |
| 4. Atención y cuidado animal | `src/modules/atencion-animal/` | `feature/atencion-animal` |
| 5. Rehabilitación, seguridad e integración | `src/modules/rehabilitacion/` | `feature/rehabilitacion` |

---

## 1. Ramas

```
main      ← versión estable (entregas)
develop   ← integración del grupo
feature/plantilla-frontend   ← esta plantilla
feature/<modulo>             ← una por integrante
```

### Traer la plantilla a tu rama (una vez que la plantilla esté en `develop`)

```bash
git fetch origin
git switch feature/<modulo>
git pull origin feature/<modulo>
git merge origin/develop
```

Después instala las dependencias y arranca:

```bash
cd frontend
npm install
cp .env.example .env.local
npm run dev
```

### Mantenerte al día

Cuando otro integrante integre algo a `develop`, repite `git fetch origin` y
`git merge origin/develop` en tu rama. Hazlo seguido: los conflictos pequeños son
fáciles de resolver.

## 2. Cómo desarrollar tu módulo

Tu carpeta ya tiene esta estructura:

```
src/modules/<modulo>/
├── module.config.tsx     Registro del módulo: rutas y enlaces del sidebar
├── pages/                Pantallas (una por ruta). Hoy hay un placeholder
├── components/           Componentes SOLO de tu módulo
├── services/             Llamadas a la API de tu módulo
└── types/                Tipos de tus tablas
```

### Paso a paso

1. **Tipos** — en `types/<modulo>.types.ts` describe tus tablas tal como llegan en el
   JSON de la API (camelCase, igual que las columnas de SQL Server). Los tipos que
   usan varios módulos (`Organizacion`, `Usuario`, `Rol`…) están en `src/types/domain.ts`.
2. **Servicio** — en `services/<modulo>.service.ts` agrega una función por endpoint usando
   `apiClient`:
   ```ts
   export const animalesService = {
     listar: (params?: { pagina?: number }) =>
       apiClient.get<Paginado<Animal>>('/api/animales', { query: params }),
     crear: (datos: NuevoAnimal) => apiClient.post<Animal>('/api/animales', datos),
   }
   ```
3. **Página** — reemplaza el `PlaceholderPage` de `pages/` por tu pantalla real. Empieza
   siempre con `PageHeader`:
   ```tsx
   export default function AnimalesPage() {
     return (
       <>
         <PageHeader
           title="Animales"
           description="Animales ingresados al refugio."
           actions={<Button><Plus aria-hidden="true" /> Registrar ingreso</Button>}
         />
         <DataTable caption="Animales" data={animales} columns={columnas} getRowId={(a) => a.idAnimal} />
       </>
     )
   }
   ```
4. **Componentes propios** — si algo solo lo usa tu módulo, va en `components/` de tu
   carpeta. Si podría servirle a otros, propónlo para `src/components/ui/` (ver §5).

### Reglas de la capa de datos

- Las páginas **nunca** llaman a `fetch` ni a `apiClient` directamente: usan el servicio
  de su módulo.
- No mezcles presentación y datos en el mismo componente grande: separa la lógica de
  carga (página) de la presentación (componentes).
- Mientras no exista el endpoint, puedes usar datos de ejemplo **en un archivo aparte**
  (p. ej. `services/demo-data.ts`) y mostrar `<SampleDataBadge />` en la pantalla.

## 3. Cómo usar los componentes compartidos

Importa siempre con el alias `@/`:

```tsx
import { Button } from '@/components/ui/button'
import { Field } from '@/components/ui/field'
import { Input } from '@/components/ui/input'
import { toast } from '@/hooks/use-toast'
import { PageHeader } from '@/components/shared/page-header'
```

- Mira **`/dashboard/componentes`** para ver cada componente funcionando y copia el uso.
- Formularios: cada campo dentro de `Field` (pone la etiqueta, la ayuda y el error de forma accesible).
- Confirmaciones de acciones destructivas: `ConfirmDialog` con `tone="danger"`.
- Mensajes tras una acción: `toast({ title: 'Campaña publicada', tone: 'success' })`.
- Reglas visuales completas: [DESIGN_SYSTEM.md](./DESIGN_SYSTEM.md).

## 4. Cómo registrar nuevas rutas

Todo se hace en **tu** `module.config.tsx`. El sistema lo descubre solo
(`src/routes/moduleRegistry.ts` usa `import.meta.glob`).

### Agregar una página nueva

```tsx
routes: [
  { path: '', title: 'Animales', component: () => import('./pages/AnimalesPage') },
  { path: 'nuevo', title: 'Registrar ingreso', component: () => import('./pages/NuevoAnimalPage') },
  { path: ':id', title: 'Ficha del animal', component: () => import('./pages/AnimalDetallePage') },
],
```

- `path` es **relativo** a `basePath` (`'nuevo'` → `/dashboard/animales/nuevo`).
- `title` es el texto que aparece en los breadcrumbs.
- `component` debe usar `import()`: así tu código solo se descarga cuando alguien entra.
- Para leer `:id` en la página: `const { id } = useParams()` de `react-router-dom`.

### Agregar un enlace al sidebar

```tsx
nav: [
  { label: 'Animales', to: '/dashboard/animales', icon: PawPrint },
  {
    label: 'Especies',
    to: '/dashboard/animales/especies',
    icon: Leaf,
    roles: ['administradorPlataforma', 'administradorOrganizacion'], // opcional
    group: 'gestion', // opcional: grupo distinto al del módulo
  },
],
```

Las rutas de detalle (`:id`, `nuevo`) normalmente **no** van en `nav`.

### Crear un módulo nuevo (raro)

Crea `src/modules/<nuevo>/module.config.tsx` con un `export default` de tipo
`ModuleDefinition` (copia uno existente). Coordina antes con el grupo.

## 5. Archivos que NO se modifican sin coordinar con el grupo

Estos archivos los usan todos. Un cambio aquí puede romper el trabajo de otros.
Si necesitas cambiarlos, avisa al grupo y hazlo en un PR separado y pequeño.

| Archivo / carpeta | Por qué |
|---|---|
| `src/App.tsx`, `src/main.tsx` | Raíz de la app |
| `src/routes/` (`AppRouter.tsx`, `moduleRegistry.ts`) | Sistema de rutas de todos |
| `src/layouts/`, `src/components/layout/` | Esqueleto común (sidebar, topbar…) |
| `src/components/ui/`, `src/components/shared/` | Design system compartido |
| `src/styles/tokens.css`, `src/styles/index.css` | Colores y estilos globales |
| `src/types/domain.ts`, `src/types/module.ts` | Tipos que usan varios módulos |
| `src/services/apiClient.ts` | Cliente HTTP de todos |
| `package.json`, `package-lock.json` | Dependencias: **no instales librerías sin acordarlo** |
| `vite.config.ts`, `tsconfig*.json`, `.oxlintrc.json` | Configuración del proyecto |

Dentro de `src/modules/<tu-modulo>/` tienes libertad total.

## 6. Convenciones

| Qué | Convención | Ejemplo |
|---|---|---|
| Carpetas de módulo | kebab-case, en español | `atencion-animal` |
| Páginas | PascalCase + `Page` | `AnimalDetallePage.tsx` |
| Componentes | kebab-case el archivo, PascalCase el componente | `animal-card.tsx` → `AnimalCard` |
| Servicios | `<modulo>.service.ts`, objeto `<modulo>Service` | `animalesService.listar()` |
| Tipos | `<modulo>.types.ts`; nombres en singular y PascalCase | `Animal`, `Especie` |
| Campos | camelCase igual que la BD; claves `id<Tabla>` | `idAnimal`, `fechaIngreso` |
| Textos de la interfaz | En español, frases cortas, voz activa | «Registrar ingreso» |
| Exportación de páginas | `export default` (lo requiere la carga perezosa) | |
| Componentes | `export function` con nombre | |

TypeScript: sin `any`. Si no sabes el tipo de algo de la API, defínelo en tu
archivo de tipos.

## 7. Flujo de Pull Requests

1. Trabaja en tu rama `feature/<modulo>` con commits pequeños y claros:
   `feat(animales): tabla de animales ingresados`, `fix(organizaciones): validación del correo`.
2. Antes de abrir el PR:
   ```bash
   git fetch origin && git merge origin/develop   # trae lo último y resuelve conflictos
   npm run build                                  # sin errores de TypeScript
   npm run lint                                   # sin errores ni avisos
   ```
   y revisa tus pantallas en móvil (DevTools → 375 px) y con el teclado (Tab).
3. Abre el PR **hacia `develop`** (no hacia `main`). En la descripción: qué hiciste,
   capturas de pantalla y si tocaste algún archivo compartido (§5).
4. Al menos **un compañero** revisa y aprueba. Si tocaste archivos compartidos, que lo
   revise el grupo.
5. Se integra a `develop`. Los demás traen los cambios con `git merge origin/develop`.
6. Cuando `develop` está estable para una entrega, se integra a `main`.

### Lista de revisión del PR

- [ ] Solo modifiqué archivos de mi módulo (o lo coordiné con el grupo).
- [ ] `npm run build` y `npm run lint` sin errores.
- [ ] Usé componentes de `components/ui/` en vez de crear duplicados.
- [ ] Sin códigos hex sueltos; solo tokens.
- [ ] Los datos ficticios llevan `SampleDataBadge`.
- [ ] Los botones sin función están deshabilitados con «Próximamente».
- [ ] Funciona en móvil y con teclado.
- [ ] No expuse ubicaciones exactas, fotos sensibles ni información veterinaria en vistas públicas.
