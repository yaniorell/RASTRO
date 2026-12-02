import type { ReactNode } from 'react'
import { cn } from '@/utils/cn'

interface EmptyStateProps {
  title: string
  description?: string
  /** Ilustración o icono. Por defecto, un nido vacío dibujado en línea. */
  illustration?: ReactNode
  /** Acción que resuelve el vacío ("Registrar primer animal"). */
  action?: ReactNode
  className?: string
}

function NestIllustration() {
  return (
    <svg viewBox="0 0 120 80" fill="none" className="h-20 w-auto text-leaf" aria-hidden="true">
      <path
        d="M14 46c10 18 82 18 92 0"
        stroke="currentColor"
        strokeWidth="2.5"
        strokeLinecap="round"
      />
      <path
        d="M20 50c14 9 66 9 80 0M26 56c12 6 56 6 68 0M18 44l12 8M34 42l6 12M86 42l-6 12M102 44l-12 8"
        stroke="currentColor"
        strokeOpacity="0.55"
        strokeWidth="1.8"
        strokeLinecap="round"
      />
      <path
        d="M60 14c-6 6-6 14 0 20 6-6 6-14 0-20Z"
        className="fill-accent-soft stroke-accent"
        strokeWidth="1.8"
      />
      <path d="M60 34V22" className="stroke-accent" strokeWidth="1.4" strokeLinecap="round" />
    </svg>
  )
}

/** Vista vacía: explica qué falta y ofrece la acción que lo resuelve. */
export function EmptyState({
  title,
  description,
  illustration,
  action,
  className,
}: EmptyStateProps) {
  return (
    <div
      className={cn(
        'flex flex-col items-center justify-center gap-3 px-6 py-12 text-center',
        className,
      )}
    >
      {illustration ?? <NestIllustration />}
      <h3 className="mt-2 font-display text-lg font-bold">{title}</h3>
      {description && <p className="max-w-sm text-sm text-muted-foreground">{description}</p>}
      {action && <div className="mt-3">{action}</div>}
    </div>
  )
}
