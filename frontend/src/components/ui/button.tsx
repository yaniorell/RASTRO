import type { ComponentProps } from 'react'
import { cva, type VariantProps } from 'class-variance-authority'
import { Slot } from 'radix-ui'
import { cn } from '@/utils/cn'
import { Spinner } from './loading-state'

const buttonVariants = cva(
  [
    'relative inline-flex shrink-0 items-center justify-center gap-2 whitespace-nowrap select-none',
    'font-display font-semibold tracking-[-0.005em] rounded-sm',
    'transition-[background-color,color,box-shadow,transform] duration-(--duration-base) ease-out',
    'active:translate-y-px disabled:pointer-events-none disabled:opacity-50',
    'focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-ring',
    '[&_svg]:size-[1.1em] [&_svg]:shrink-0',
  ],
  {
    variants: {
      variant: {
        primary:
          'bg-primary text-primary-foreground shadow-xs hover:bg-primary-hover hover:shadow-sm',
        secondary: 'bg-secondary text-secondary-foreground hover:bg-secondary-hover',
        outline:
          'border border-border-strong bg-transparent text-primary hover:bg-surface hover:border-primary',
        ghost: 'bg-transparent text-foreground hover:bg-muted',
        accent: 'bg-accent text-accent-foreground hover:brightness-95',
        danger: 'bg-danger text-primary-foreground hover:brightness-110',
        inverse: 'bg-on-inverse text-primary hover:bg-surface',
        link: 'h-auto px-0 text-primary underline-offset-4 hover:underline',
      },
      size: {
        sm: 'h-8 px-3 text-sm',
        md: 'h-10 px-4 text-[0.9375rem]',
        lg: 'h-12 px-6 text-base',
        icon: 'size-10',
        'icon-sm': 'size-8',
      },
    },
    defaultVariants: { variant: 'primary', size: 'md' },
  },
)

export interface ButtonProps
  extends ComponentProps<'button'>,
    VariantProps<typeof buttonVariants> {
  /** Renderiza el hijo (p. ej. <Link>) con estilos de botón. */
  asChild?: boolean
  /** Muestra un spinner y deshabilita el botón. */
  loading?: boolean
}

export function Button({
  className,
  variant,
  size,
  asChild = false,
  loading = false,
  disabled,
  children,
  ...props
}: ButtonProps) {
  const Comp = asChild ? Slot.Root : 'button'
  return (
    <Comp
      data-slot="button"
      className={cn(buttonVariants({ variant, size }), className)}
      disabled={asChild ? undefined : disabled || loading}
      aria-busy={loading || undefined}
      {...props}
    >
      {asChild ? (
        children
      ) : (
        <>
          {loading && <Spinner className="size-4" label="Procesando" />}
          {children}
        </>
      )}
    </Comp>
  )
}

// oxlint-disable-next-line react/only-export-components
export { buttonVariants }
