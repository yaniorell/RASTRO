import { createBrowserRouter, RouterProvider, type RouteObject } from 'react-router-dom'
import type { ComponentType } from 'react'
import NotFoundPage from '@/pages/NotFoundPage'
import { LoadingState } from '@/components/ui/loading-state'
import { modules } from './moduleRegistry'
import { RequireAuth } from './RequireAuth'

/**
 * Convierte un import dinámico en una ruta perezosa de React Router.
 * Cada página/layout queda en su propio archivo JS y se descarga al visitarla.
 */
function lazyPage(load: () => Promise<{ default: ComponentType }>): RouteObject['lazy'] {
  return async () => ({ Component: (await load()).default })
}

/* Rutas de los módulos, generadas desde el registro (ver moduleRegistry.ts). */
const moduleRoutes: RouteObject[] = modules.flatMap((m) =>
  m.routes.map((r) => ({
    path: r.path ? `${m.basePath}/${r.path}` : m.basePath,
    lazy: lazyPage(r.component),
  })),
)

const router = createBrowserRouter([
  {
    // Se muestra mientras carga la primera página de la sesión.
    hydrateFallbackElement: <LoadingState className="min-h-dvh" message="Cargando RASTRO…" />,
    children: [
      {
        lazy: lazyPage(() => import('@/layouts/PublicLayout')),
        children: [{ path: '/', lazy: lazyPage(() => import('@/pages/public/HomePage')) }],
      },
      {
        path: '/login',
        lazy: lazyPage(() => import('@/pages/auth/LoginPage')),
      },
      {
        path: '/register',
        lazy: lazyPage(() => import('@/pages/auth/RegisterPage')),
      },
      {
        element: <RequireAuth />,
        children: [
          {
            path: '/dashboard',
            lazy: lazyPage(() => import('@/layouts/DashboardLayout')),
            children: [
              { index: true, lazy: lazyPage(() => import('@/pages/dashboard/DashboardHome')) },
              {
                path: 'componentes',
                lazy: lazyPage(() => import('@/pages/dashboard/ComponentsGuidePage')),
              },
              ...moduleRoutes,
            ],
          },
        ],
      },
      { path: '*', element: <NotFoundPage /> },
    ],
  },
])

export function AppRouter() {
  return <RouterProvider router={router} />
}
