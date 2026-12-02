import type { ReactNode } from 'react'
import { AlertDialog } from 'radix-ui'
import { TriangleAlert } from 'lucide-react'
import { cn } from '@/utils/cn'
import { Button } from './button'
import { overlayClasses, panelClasses } from './styles'

interface ConfirmDialogProps {
  open: boolean
  onOpenChange: (open: boolean) => void
  title: string
  description: ReactNode
  /** Texto del botón que confirma; nombra la acción ("Eliminar campaña"), no "Aceptar". */
  confirmLabel: string
  cancelLabel?: string
  onConfirm: () => void
  /** "danger" para acciones destructivas o irreversibles. */
  tone?: 'default' | 'danger'
  loading?: boolean
}

/**
 * Confirmación de acciones importantes. Usa AlertDialog: no se cierra al hacer
 * clic fuera y el foco inicial va a "Cancelar" (la opción segura).
 */
export function ConfirmDialog({
  open,
  onOpenChange,
  title,
  description,
  confirmLabel,
  cancelLabel = 'Cancelar',
  onConfirm,
  tone = 'default',
  loading,
}: ConfirmDialogProps) {
  return (
    <AlertDialog.Root open={open} onOpenChange={onOpenChange}>
      <AlertDialog.Portal>
        <AlertDialog.Overlay className={overlayClasses} />
        <AlertDialog.Content className={cn(panelClasses, 'max-w-md')}>
          <div className="flex gap-4">
            {tone === 'danger' && (
              <span className="mt-0.5 inline-flex size-10 shrink-0 items-center justify-center rounded-full bg-danger-soft text-danger">
                <TriangleAlert className="size-5" aria-hidden="true" />
              </span>
            )}
            <div className="flex flex-col gap-1.5">
              <AlertDialog.Title className="font-display text-h3 font-bold">{title}</AlertDialog.Title>
              <AlertDialog.Description className="text-[0.9375rem] leading-relaxed text-muted-foreground">
                {description}
              </AlertDialog.Description>
            </div>
          </div>
          <div className="mt-6 flex flex-col-reverse gap-2 sm:flex-row sm:justify-end">
            <AlertDialog.Cancel asChild>
              <Button variant="ghost">{cancelLabel}</Button>
            </AlertDialog.Cancel>
            <Button
              variant={tone === 'danger' ? 'danger' : 'primary'}
              loading={loading}
              onClick={onConfirm}
            >
              {confirmLabel}
            </Button>
          </div>
        </AlertDialog.Content>
      </AlertDialog.Portal>
    </AlertDialog.Root>
  )
}
