import { Leaf, PawPrint } from 'lucide-react'
import type { ModuleDefinition } from '@/types/module'

/*
 * Módulo 3: Gestión de animales.
 * Registro automático: el router y el sidebar leen este archivo (ver routes/moduleRegistry.ts).
 */
const animalesModule: ModuleDefinition = {
  id: 'animales',
  label: 'Animales',
  description: 'Animales ingresados, especies, datos de rescate, historial y estado.',
  icon: PawPrint,
  basePath: '/dashboard/animales',
  order: 10,
  group: 'gestion',
  owner: 'Integrante del módulo 3',
  routes: [
    {
      path: '',
      title: 'Animales',
      component: () => import('./pages/AnimalesPage'),
    },
    {
      // Ruta estática antes de ':id' para que React Router la priorice.
      path: 'especies',
      title: 'Catálogo de especies',
      component: () => import('./pages/EspeciesPage'),
    },
    {
      path: ':id',
      title: 'Ficha del animal',
      component: () => import('./pages/AnimalDetallePage'),
    },
  ],
  nav: [
    {
      label: 'Animales',
      to: '/dashboard/animales',
      icon: PawPrint,
      roles: ['administradorPlataforma', 'administradorOrganizacion', 'veterinario', 'cuidador'],
    },
    {
      label: 'Catálogo de especies',
      to: '/dashboard/animales/especies',
      icon: Leaf,
      roles: ['administradorPlataforma'],
      group: 'sistema',
    },
  ],
}

export default animalesModule
