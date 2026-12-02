import { Building2 } from 'lucide-react'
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
  ],
  nav: [
    {
      label: 'Organizaciones',
      to: '/dashboard/organizaciones',
      icon: Building2,
      roles: ['administradorPlataforma', 'administradorOrganizacion'],
    },
  ],
}

export default organizacionesModule
