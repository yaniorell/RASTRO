import type { ComponentType } from 'react'
import type { LucideIcon } from 'lucide-react'
import type { Rol } from './domain'

/** Una ruta dentro de un módulo. `path` es relativo a la basePath del módulo. */
export interface ModuleRoute {
  /** '' = página inicial del módulo; 'nuevo', ':id', etc. */
  path: string
  /** Carga perezosa: el código del módulo solo se descarga al visitarlo. */
  component: () => Promise<{ default: ComponentType }>
  /** Texto para los breadcrumbs. */
  title: string
}

/** Enlace que aparece en el sidebar. */
export interface ModuleNavItem {
  label: string
  /** Ruta absoluta, p. ej. '/dashboard/animales'. */
  to: string
  icon: LucideIcon
  /** Roles que lo ven. Sin valor = todos los usuarios autenticados. */
  roles?: Rol[]
  /** Grupo del sidebar si es distinto al del módulo. */
  group?: ModuleGroup
}

export type ModuleGroup = 'gestion' | 'comunidad' | 'sistema'

/**
 * Contrato que cumple cada módulo en src/modules/<modulo>/module.config.tsx.
 * El registro (routes/moduleRegistry.ts) los descubre solo: no hay que tocar
 * App.tsx, el router ni el Sidebar para agregar un módulo.
 */
export interface ModuleDefinition {
  /** Igual al nombre de la carpeta: 'organizaciones', 'animales'… */
  id: string
  label: string
  description: string
  icon: LucideIcon
  /** Ruta base absoluta, p. ej. '/dashboard/animales'. */
  basePath: string
  /** Orden en el sidebar (menor = más arriba). */
  order: number
  /** Grupo del sidebar donde aparece. */
  group: ModuleGroup
  /** Integrante responsable (para saber a quién preguntar). */
  owner: string
  routes: ModuleRoute[]
  nav: ModuleNavItem[]
}
