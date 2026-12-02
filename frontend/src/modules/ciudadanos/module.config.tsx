import { UsersRound } from 'lucide-react'
import type { ModuleDefinition } from '@/types/module'

/*
 * Módulo 2: Ciudadanos y participación.
 * Registro automático: el router y el sidebar leen este archivo (ver routes/moduleRegistry.ts).
 */
const ciudadanosModule: ModuleDefinition = {
  id: 'ciudadanos',
  label: 'Ciudadanos',
  description: 'Registro de ciudadanos, reportes de animales en peligro, seguimiento y voluntariado.',
  icon: UsersRound,
  basePath: '/dashboard/ciudadanos',
  order: 50,
  group: 'comunidad',
  owner: 'Integrante del módulo 2',
  routes: [
    {
      path: '',
      title: 'Ciudadanos',
      component: () => import('./pages/CiudadanosPage'),
    },
  ],
  nav: [
    {
      label: 'Ciudadanos',
      to: '/dashboard/ciudadanos',
      icon: UsersRound,
    },
  ],
}

export default ciudadanosModule
