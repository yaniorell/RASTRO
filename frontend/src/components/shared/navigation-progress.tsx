import { useNavigation } from 'react-router-dom'
import { cn } from '@/utils/cn'

/**
 * Barra fina en el borde superior mientras se descarga la página siguiente
 * (las rutas son perezosas). Se anuncia a lectores de pantalla.
 */
export function NavigationProgress() {
  const loading = useNavigation().state === 'loading'
  return (
    <div
      role="progressbar"
      aria-label="Cargando página"
      aria-hidden={!loading}
      className={cn(
        'pointer-events-none fixed inset-x-0 top-0 z-[60] h-0.5 origin-left bg-accent transition-[opacity,transform] ease-out',
        loading
          ? 'scale-x-90 opacity-100 duration-[2000ms]'
          : 'scale-x-100 opacity-0 duration-(--duration-slow)',
      )}
    />
  )
}
