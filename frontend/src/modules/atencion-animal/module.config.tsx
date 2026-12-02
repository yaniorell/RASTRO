import { Stethoscope } from 'lucide-react'
import type { ModuleDefinition } from '@/types/module'

/*
 * Módulo 4: Atención y cuidado animal.
 * Registro automático: el router y el sidebar leen este archivo (ver routes/moduleRegistry.ts).
 */
const atencionAnimalModule: ModuleDefinition = {
  id: 'atencion-animal',
  label: 'Atención y cuidado',
  description: 'Historial veterinario, diagnósticos, tratamientos, alimentación, recintos y cuidadores.',
  icon: Stethoscope,
  basePath: '/dashboard/atencion-animal',
  order: 20,
  group: 'gestion',
  owner: 'Integrante del módulo 4',
  routes: [
    {
      path: '',
      title: 'Atención y cuidado',
      component: () => import('./pages/AtencionAnimalPage'),
    },
  ],
  nav: [
    {
      label: 'Atención y cuidado',
      to: '/dashboard/atencion-animal',
      icon: Stethoscope,
      roles: ['administradorPlataforma', 'administradorOrganizacion', 'veterinario', 'cuidador'],
    },
  ],
}

export default atencionAnimalModule
