import type { ComponentProps } from 'react'
import { cva, type VariantProps } from 'class-variance-authority'
import { cn } from '@/utils/cn'

const cardVariants = cva('relative rounded-lg', {
  variants: {
    variant: {
      /** Panel estándar sobre el fondo marfil. */
      default: 'border border-border bg-surface shadow-xs',
      /** Zona hundida, para agrupar sin competir con el contenido. */
      sunken: 'bg-surface-sunken',
      /** Bloque oscuro de énfasis (máximo uno por vista). */
      inverse: 'bg-surface-inverse text-on-inverse',
      /** Sin caja: solo estructura, para composiciones editoriales. */
      plain: '',
    },
    interactive: {
      true: 'cursor-pointer transition-[box-shadow,transform,border-color] duration-(--duration-base) ease-out hover:-translate-y-0.5 hover:border-border-strong hover:shadow-md focus-within:shadow-md',
      false: '',
    },
  },
  defaultVariants: { variant: 'default', interactive: false },
})

export interface CardProps extends ComponentProps<'div'>, VariantProps<typeof cardVariants> {}

export function Card({ className, variant, interactive, ...props }: CardProps) {
  return <div className={cn(cardVariants({ variant, interactive }), className)} {...props} />
}

export function CardHeader({ className, ...props }: ComponentProps<'div'>) {
  return (
    <div
      className={cn('flex items-start justify-between gap-4 px-5 pt-5 sm:px-6 sm:pt-6', className)}
      {...props}
    />
  )
}

export function CardTitle({ className, ...props }: ComponentProps<'h3'>) {
  return <h3 className={cn('font-display text-lg font-bold tracking-tight', className)} {...props} />
}

export function CardDescription({ className, ...props }: ComponentProps<'p'>) {
  return <p className={cn('mt-1 text-sm text-muted-foreground', className)} {...props} />
}

export function CardContent({ className, ...props }: ComponentProps<'div'>) {
  return <div className={cn('px-5 py-5 sm:px-6', className)} {...props} />
}

export function CardFooter({ className, ...props }: ComponentProps<'div'>) {
  return (
    <div
      className={cn('flex items-center gap-3 border-t border-border px-5 py-4 sm:px-6', className)}
      {...props}
    />
  )
}
