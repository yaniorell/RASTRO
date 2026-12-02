import { cloneElement, isValidElement, useId, type ReactElement, type ReactNode } from 'react'
import { cn } from '@/utils/cn'
import { Label } from './label'

export interface FieldControlProps {
  id: string
  'aria-describedby'?: string
  'aria-invalid'?: boolean
  'aria-required'?: boolean
}

interface FieldProps {
  label: string
  /**
   * Un único control (Input, Textarea…): Field le inyecta id y aria-*.
   * Para controles compuestos (Select) usa una función:
   * {(control) => <Select><SelectTrigger {...control} />…</Select>}
   */
  children: ReactElement<Record<string, unknown>> | ((control: FieldControlProps) => ReactNode)
  hint?: ReactNode
  error?: string
  required?: boolean
  className?: string
}

/**
 * Envuelve un control de formulario con su etiqueta, texto de ayuda y error,
 * enlazados por id para lectores de pantalla.
 */
export function Field({ label, children, hint, error, required, className }: FieldProps) {
  const id = useId()
  const hintId = hint ? `${id}-hint` : undefined
  const errorId = error ? `${id}-error` : undefined
  const describedBy = [hintId, errorId].filter(Boolean).join(' ') || undefined

  const controlProps: FieldControlProps = {
    id,
    'aria-describedby': describedBy,
    'aria-invalid': error ? true : undefined,
    'aria-required': required || undefined,
  }
  const control =
    typeof children === 'function'
      ? children(controlProps)
      : isValidElement(children)
        ? cloneElement(children, { ...controlProps })
        : children

  return (
    <div className={cn('flex flex-col gap-1.5', className)}>
      <Label htmlFor={id}>
        {label}
        {required && (
          <span className="ml-0.5 text-danger" aria-hidden="true">
            *
          </span>
        )}
      </Label>
      {control}
      {hint && !error && (
        <p id={hintId} className="text-[0.8125rem] text-muted-foreground">
          {hint}
        </p>
      )}
      {error && (
        <p id={errorId} role="alert" className="text-[0.8125rem] font-medium text-danger">
          {error}
        </p>
      )}
    </div>
  )
}
