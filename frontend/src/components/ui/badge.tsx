import type { ComponentProps } from 'react'
import { cva, type VariantProps } from 'class-variance-authority'
import { cn } from '@/utils/cn'

/*
 * Etiqueta con forma de hoja: dos esquinas redondeadas y dos casi rectas.
 * Es una de las firmas visuales de RASTRO; úsala para estados y categorías.
 */
const badgeVariants = cva(
  'inline-flex items-center gap-1.5 whitespace-nowrap rounded-[10px_3px_10px_3px] font-medium leading-none',
  {
    variants: {
      tone: {
        neutral: 'bg-muted text-secondary-foreground',
        forest: 'bg-primary text-primary-foreground',
        leaf: 'bg-success-soft text-leaf-text',
        sand: 'bg-accent-soft text-accent-text',
        info: 'bg-info-soft text-info',
        warning: 'bg-warning-soft text-warning',
        danger: 'bg-danger-soft text-danger',
        outline: 'border border-border-strong text-muted-foreground',
      },
      size: {
        sm: 'px-2 py-1 text-[0.6875rem]',
        md: 'px-2.5 py-1.5 text-xs',
      },
    },
    defaultVariants: { tone: 'neutral', size: 'md' },
  },
)

export interface BadgeProps extends ComponentProps<'span'>, VariantProps<typeof badgeVariants> {
  /** Punto de color delante del texto (útil para estados). */
  dot?: boolean
}

export function Badge({ className, tone, size, dot, children, ...props }: BadgeProps) {
  return (
    <span className={cn(badgeVariants({ tone, size }), className)} {...props}>
      {dot && <span className="size-1.5 rounded-full bg-current" aria-hidden="true" />}
      {children}
    </span>
  )
}
