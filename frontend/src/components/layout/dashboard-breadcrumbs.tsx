import { useLocation } from 'react-router-dom'
import { Breadcrumb, type BreadcrumbItem } from '@/components/ui/breadcrumb'
import { findModuleByPath } from '@/routes/moduleRegistry'

/**
 * Breadcrumbs automáticos: Panel › Módulo › Página, a partir de la URL
 * y de los títulos que cada módulo declara en sus rutas.
 */
export function DashboardBreadcrumbs({ className }: { className?: string }) {
  const { pathname } = useLocation()
  const items: BreadcrumbItem[] = [{ label: 'Panel', to: '/dashboard' }]
  const mod = findModuleByPath(pathname)

  if (pathname.startsWith('/dashboard/componentes')) {
    items.push({ label: 'Guía de componentes' })
  } else if (mod) {
    items.push({ label: mod.label, to: mod.basePath })
    const rest = pathname.slice(mod.basePath.length).replace(/^\//, '')
    if (rest) {
      const route = mod.routes.find((r) => {
        const pattern = new RegExp(`^${r.path.replace(/:[^/]+/g, '[^/]+')}$`)
        return r.path !== '' && pattern.test(rest)
      })
      items.push({ label: route?.title ?? 'Detalle' })
    }
  }

  // El último elemento es la página actual (sin enlace).
  const last = items[items.length - 1]
  items[items.length - 1] = { label: last.label }

  return <Breadcrumb items={items} className={className} />
}
