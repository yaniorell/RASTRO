import { cn } from '@/utils/cn'

/*
 * Clases compartidas entre varios componentes de ui/.
 * Viven en un .ts aparte para que los archivos .tsx solo exporten componentes
 * (requisito del Fast Refresh de Vite).
 */

/** Input, Textarea, SearchBar y el disparador de Select. */
export const fieldControlClasses = cn(
  'w-full rounded-sm border border-input bg-surface px-3 text-[0.9375rem] text-foreground shadow-xs',
  'placeholder:text-muted-foreground/80',
  'transition-[border-color,box-shadow] duration-(--duration-base)',
  'hover:border-border-strong',
  'focus-visible:outline-none focus-visible:border-primary focus-visible:ring-3 focus-visible:ring-ring/20',
  'aria-invalid:border-danger aria-invalid:focus-visible:ring-danger/20',
  'disabled:cursor-not-allowed disabled:bg-muted disabled:opacity-70',
)

/** Fondo oscurecido detrás de Dialog / ConfirmDialog. */
export const overlayClasses = cn(
  'fixed inset-0 z-50 bg-surface-inverse/50 backdrop-blur-[2px]',
  'data-[state=open]:animate-in data-[state=open]:fade-in-0',
  'data-[state=closed]:animate-out data-[state=closed]:fade-out-0',
)

/** Panel centrado de Dialog / ConfirmDialog. */
export const panelClasses = cn(
  'fixed top-1/2 left-1/2 z-50 w-[calc(100%-2rem)] max-w-lg -translate-x-1/2 -translate-y-1/2',
  'rounded-lg border border-border bg-surface p-6 shadow-lg',
  'data-[state=open]:animate-in data-[state=open]:fade-in-0 data-[state=open]:zoom-in-[0.97] data-[state=open]:slide-in-from-bottom-2',
  'data-[state=closed]:animate-out data-[state=closed]:fade-out-0 data-[state=closed]:zoom-out-[0.97]',
  'duration-(--duration-slow) ease-out',
)
