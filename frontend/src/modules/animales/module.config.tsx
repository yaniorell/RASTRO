import { PawPrint } from 'lucide-react'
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
  ],
  nav: [
    {
      label: 'Animales',
      to: '/dashboard/animales',
      icon: PawPrint,
    },
  ],
}

export default animalesModule
