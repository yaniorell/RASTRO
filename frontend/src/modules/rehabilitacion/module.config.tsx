import { Trees, ShieldCheck } from 'lucide-react'
import type { ModuleDefinition } from '@/types/module'

/*
 * Módulo 5: Rehabilitación, seguridad e integración.
 * Registro automático: el router y el sidebar leen este archivo (ver routes/moduleRegistry.ts).
 */
const rehabilitacionModule: ModuleDefinition = {
  id: 'rehabilitacion',
  label: 'Rehabilitación',
  description: 'Rehabilitación, liberaciones, traslados, destinos finales, roles y permisos.',
  icon: Trees,
  basePath: '/dashboard/rehabilitacion',
  order: 30,
  group: 'gestion',
  owner: 'Integrante del módulo 5',
  routes: [
    {
      path: '',
      title: 'Rehabilitación',
      component: () => import('./pages/RehabilitacionPage'),
    },
    {
      path: 'usuarios',
      title: 'Usuarios y permisos',
      component: () => import('./pages/UsuariosPermisosPage'),
    },
  ],
  nav: [
    {
      label: 'Rehabilitación',
      to: '/dashboard/rehabilitacion',
      icon: Trees,
    },
    {
      label: 'Usuarios y permisos',
      to: '/dashboard/rehabilitacion/usuarios',
      icon: ShieldCheck,
      group: 'sistema',
      roles: ['administradorPlataforma', 'administradorOrganizacion'],
    },
  ],
}

export default rehabilitacionModule
