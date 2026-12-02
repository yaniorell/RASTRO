import type { ComponentProps } from 'react'
import { cn } from '@/utils/cn'

/** Bloque de carga con un barrido suave. Úsalo con el tamaño del contenido final. */
export function Skeleton({ className, ...props }: ComponentProps<'div'>) {
  return (
    <div
      aria-hidden="true"
      className={cn(
        'relative overflow-hidden rounded-sm bg-surface-sunken',
        'after:absolute after:inset-0 after:-translate-x-full after:animate-shimmer',
        'after:bg-linear-to-r after:from-transparent after:via-surface/70 after:to-transparent',
        className,
      )}
      {...props}
    />
  )
}
