import { cn } from '@/utils/cn'

interface SpinnerProps {
  className?: string
  /** Texto para lectores de pantalla. */
  label?: string
}

/** Indicador circular inspirado en un anillo de crecimiento de árbol. */
export function Spinner({ className, label = 'Cargando' }: SpinnerProps) {
  return (
    <span role="status" className={cn('inline-flex size-5', className)}>
      <svg viewBox="0 0 24 24" fill="none" className="size-full animate-spin [animation-duration:900ms]">
        <circle cx="12" cy="12" r="9.5" stroke="currentColor" strokeOpacity="0.2" strokeWidth="2.5" />
        <path d="M21.5 12A9.5 9.5 0 0 0 12 2.5" stroke="currentColor" strokeWidth="2.5" strokeLinecap="round" />
      </svg>
      <span className="sr-only">{label}</span>
    </span>
  )
}

interface LoadingStateProps {
  message?: string
  className?: string
}

/** Estado de carga para una sección completa. */
export function LoadingState({ message = 'Cargando información…', className }: LoadingStateProps) {
  return (
    <div
      className={cn(
        'flex min-h-48 flex-col items-center justify-center gap-3 text-muted-foreground',
        className,
      )}
    >
      <Spinner className="size-7 text-leaf-text" label={message} />
      <p className="text-sm">{message}</p>
    </div>
  )
}
