import { Building2, Settings2 } from 'lucide-react'
import type { ModuleDefinition } from '@/types/module'

/*
 * Módulo 1: Organizaciones y comunidad.
 * Este archivo es lo ÚNICO que el sistema necesita para registrar el módulo:
 * el router y el sidebar lo leen automáticamente (ver routes/moduleRegistry.ts).
 */
const organizacionesModule: ModuleDefinition = {
  id: 'organizaciones',
  label: 'Organizaciones',
  description: 'Perfiles de organizaciones, publicaciones, campañas, canales de donación y necesidades.',
  icon: Building2,
  basePath: '/dashboard/organizaciones',
  order: 40,
  group: 'comunidad',
  owner: 'Integrante del módulo 1',
  routes: [
    {
      path: '',
      title: 'Organizaciones',
      component: () => import('./pages/OrganizacionesPage'),
    },
    {
      // Ruta estática: React Router la prefiere sobre ':id'.
      path: 'gestion',
      title: 'Gestionar mi organización',
      component: () => import('./pages/GestionOrganizacionPage'),
    },
    {
      path: ':id',
      title: 'Perfil de la organización',
      component: () => import('./pages/OrganizacionDetallePage'),
    },
  ],
  nav: [
    {
      // Directorio de datos públicos: lo ven todos los usuarios.
      label: 'Organizaciones',
      to: '/dashboard/organizaciones',
      icon: Building2,
    },
    {
      label: 'Mi organización',
      to: '/dashboard/organizaciones/gestion',
      icon: Settings2,
      roles: ['administradorOrganizacion'],
    },
  ],
}

export default organizacionesModule
