import { cn } from '@/utils/cn'
import { PawPrint } from './paw-print'

interface LogoProps {
  /** Oculta el nombre y deja solo el símbolo (sidebar colapsado). */
  compact?: boolean
  /** Para fondos oscuros. */
  inverse?: boolean
  className?: string
}

/** Símbolo: huella dentro de una hoja. Marca: RASTRO. */
export function Logo({ compact = false, inverse = false, className }: LogoProps) {
  return (
    <span className={cn('inline-flex items-center gap-2.5', className)}>
      <span
        className={cn(
          'inline-flex size-9 shrink-0 items-center justify-center rounded-[14px_4px_14px_4px]',
          inverse ? 'bg-accent text-primary' : 'bg-primary text-accent',
        )}
        aria-hidden="true"
      >
        <PawPrint className="size-5 -rotate-12" />
      </span>
      {!compact && (
        <span
          className={cn(
            'font-display text-[1.3125rem] leading-none font-extrabold tracking-[0.04em]',
            inverse ? 'text-on-inverse' : 'text-primary',
          )}
        >
          RASTRO
        </span>
      )}
      {compact && <span className="sr-only">RASTRO</span>}
    </span>
  )
}
