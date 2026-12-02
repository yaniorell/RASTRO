# RASTRO: frontend

Plataforma web que conecta a los refugios y organizaciones de rescate de fauna
silvestre de Santa Cruz (Bolivia) con la ciudadanía. Busca dar visibilidad al
trabajo de rescate y concientizar sobre la caza furtiva, el tráfico de fauna y la
mala gestión de zoológicos.

Este directorio contiene la **plantilla frontend compartida**: el design system,
los layouts, la landing pública, el panel de gestión de demostración y la
estructura para que cada integrante desarrolle su módulo sin pisar a los demás.
El backend (ASP.NET Core Web API + SQL Server) vive aparte.

> Todo lo que aparece con la etiqueta **«Datos de ejemplo»** es ficticio.
> Las pantallas con la etiqueta **«En desarrollo»** son placeholders.

---

## Tecnologías

| Área | Herramienta |
|---|---|
| Lenguaje y UI | React 19 + TypeScript |
| Build y servidor de desarrollo | Vite 8 |
| Estilos | Tailwind CSS v4 con tokens propios (`src/styles/tokens.css`) |
| Componentes accesibles | Primitivas de Radix UI con el patrón de shadcn/ui (`src/components/ui/`) |
| Rutas | React Router 7 (carga perezosa por ruta) |
| Animaciones | Motion (Framer Motion) — respeta `prefers-reduced-motion` |
| Gráficos | Recharts (solo en el panel) |
| Iconos | Lucide |
| Tipografías | Manrope (títulos) e Inter (texto), servidas localmente con Fontsource |
| Lint | oxlint |

## Requisitos

- **Node.js 20.19+ o 22.12+** (lo exige Vite 8). Comprueba con `node -v`.
- npm (viene con Node).

## Instalación

```bash
cd frontend
npm install
cp .env.example .env.local   # en Windows PowerShell: Copy-Item .env.example .env.local
```

En `.env.local` ajusta la URL de la API:

```
VITE_API_URL=http://localhost:5000
```

`.env.local` no se sube a Git.

## Ejecución local

```bash
npm run dev
```

Abre http://localhost:5173.

| Ruta | Qué es |
|---|---|
| `/` | Landing pública |
| `/dashboard` | Panel general (demostración) |
| `/dashboard/componentes` | **Guía de componentes**: catálogo vivo del design system |
| `/dashboard/<modulo>` | Página de cada módulo (`organizaciones`, `ciudadanos`, `animales`, `atencion-animal`, `rehabilitacion`) |

## Scripts

| Comando | Qué hace |
|---|---|
| `npm run dev` | Servidor de desarrollo con recarga instantánea |
| `npm run build` | Verifica tipos (`tsc -b`) y genera la versión de producción en `dist/` |
| `npm run preview` | Sirve `dist/` para probar el build |
| `npm run lint` | Revisa el código con oxlint |

Antes de abrir un Pull Request, `npm run build` y `npm run lint` deben terminar sin errores.

## Estructura de carpetas

```
frontend/
├── .env.example              Plantilla de variables de entorno
├── components.json           Configuración de shadcn/ui (para `npx shadcn add`)
├── vite.config.ts            Alias @/, Tailwind y división del bundle
└── src/
    ├── App.tsx               Solo proveedores globales + router (no se toca)
    ├── main.tsx              Punto de entrada
    ├── assets/images/        Fotos de la landing + photos.ts + CREDITS.md
    ├── styles/
    │   ├── tokens.css        Colores, radios, sombras, movimiento (fuente de verdad)
    │   └── index.css         Conexión de tokens con Tailwind + estilos base
    ├── components/
    │   ├── ui/               Componentes base: Button, Input, DataTable, Modal…
    │   ├── shared/           Identidad de RASTRO: huellas, topografía, logo, PageHeader…
    │   └── layout/           Sidebar, Topbar, navbar y footer públicos
    ├── layouts/              PublicLayout y DashboardLayout
    ├── pages/
    │   ├── public/           Landing (una sección por archivo en home/)
    │   └── dashboard/        Panel general y guía de componentes
    ├── modules/              ← UNA CARPETA POR INTEGRANTE
    │   ├── organizaciones/   module.config.tsx, pages/, components/, services/, types/
    │   ├── ciudadanos/
    │   ├── animales/
    │   ├── atencion-animal/
    │   └── rehabilitacion/
    ├── routes/
    │   ├── AppRouter.tsx     Rutas fijas + rutas de módulos (automáticas)
    │   └── moduleRegistry.ts Descubre los módulos solo
    ├── services/
    │   ├── apiClient.ts      Cliente HTTP único hacia la API
    │   └── demo/             Sesión simulada (datos de ejemplo)
    ├── hooks/                Hooks compartidos (toasts, estado persistente)
    ├── types/                Tipos compartidos: dominio (Rol, Organizacion…) y módulo
    └── utils/                Utilidades (cn)
```

## Más documentación

- [CONTRIBUTING.md](./CONTRIBUTING.md) — ramas, cómo desarrollar tu módulo, cómo registrar rutas y flujo de Pull Requests.
- [DESIGN_SYSTEM.md](./DESIGN_SYSTEM.md) — colores, tipografía, espaciados, componentes y reglas de uso.
- [SKILLS_USED.md](./SKILLS_USED.md) — herramientas de diseño usadas al construir la plantilla.
- [src/assets/images/CREDITS.md](./src/assets/images/CREDITS.md) — créditos de las fotografías.
