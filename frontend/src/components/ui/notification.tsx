import type { ReactNode } from 'react'
import { Toast as ToastPrimitive } from 'radix-ui'
import { CircleCheck, Info, TriangleAlert, OctagonAlert, X, type LucideIcon } from 'lucide-react'
import { cn } from '@/utils/cn'
import { dismissToast, useToasts, type ToastTone } from '@/hooks/use-toast'

const toneStyles: Record<ToastTone, { icon: LucideIcon; classes: string; iconClasses: string }> = {
  success: { icon: CircleCheck, classes: 'border-l-leaf', iconClasses: 'text-leaf-text' },
  info: { icon: Info, classes: 'border-l-info', iconClasses: 'text-info' },
  warning: { icon: TriangleAlert, classes: 'border-l-warning', iconClasses: 'text-warning' },
  danger: { icon: OctagonAlert, classes: 'border-l-danger', iconClasses: 'text-danger' },
}

const softBg: Record<ToastTone, string> = {
  success: 'bg-success-soft',
  info: 'bg-info-soft',
  warning: 'bg-warning-soft',
  danger: 'bg-danger-soft',
}

/* ------------------------------------------------------------------------ */
/* Notification: aviso dentro de la página (no desaparece solo).            */
/* ------------------------------------------------------------------------ */
interface NotificationProps {
  tone?: ToastTone
  title: string
  children?: ReactNode
  action?: ReactNode
  onDismiss?: () => void
  className?: string
}

export function Notification({
  tone = 'info',
  title,
  children,
  action,
  onDismiss,
  className,
}: NotificationProps) {
  const { icon: Icon, iconClasses } = toneStyles[tone]
  return (
    <div
      role={tone === 'danger' || tone === 'warning' ? 'alert' : 'status'}
      className={cn('flex gap-3 rounded-md p-4', softBg[tone], className)}
    >
      <Icon className={cn('mt-0.5 size-5 shrink-0', iconClasses)} aria-hidden="true" />
      <div className="min-w-0 flex-1">
        <p className="font-display text-sm font-bold">{title}</p>
        {children && <div className="mt-1 text-sm text-foreground/80">{children}</div>}
        {action && <div className="mt-3">{action}</div>}
      </div>
      {onDismiss && (
        <button
          type="button"
          onClick={onDismiss}
          className="-m-1 inline-flex size-7 shrink-0 items-center justify-center rounded-sm text-muted-foreground hover:bg-surface/60"
          aria-label="Cerrar aviso"
        >
          <X className="size-4" aria-hidden="true" />
        </button>
      )}
    </div>
  )
}

/* ------------------------------------------------------------------------ */
/* Toaster: se monta UNA vez (en App). Muestra lo que se envía con toast(). */
/* ------------------------------------------------------------------------ */
export function Toaster() {
  const toasts = useToasts()
  return (
    <ToastPrimitive.Provider swipeDirection="right" duration={5000} label="Notificación">
      {toasts.map((t) => {
        const { icon: Icon, classes, iconClasses } = toneStyles[t.tone]
        return (
          <ToastPrimitive.Root
            key={t.id}
            onOpenChange={(open) => !open && dismissToast(t.id)}
            className={cn(
              'flex items-start gap-3 rounded-md border border-l-4 border-border bg-surface p-4 shadow-lg',
              'data-[state=open]:animate-in data-[state=open]:slide-in-from-right-8 data-[state=open]:fade-in-0',
              'data-[state=closed]:animate-out data-[state=closed]:fade-out-0',
              'data-[swipe=move]:translate-x-(--radix-toast-swipe-move-x)',
              classes,
            )}
          >
            <Icon className={cn('mt-0.5 size-5 shrink-0', iconClasses)} aria-hidden="true" />
            <div className="min-w-0 flex-1">
              <ToastPrimitive.Title className="font-display text-sm font-bold">
                {t.title}
              </ToastPrimitive.Title>
              {t.description && (
                <ToastPrimitive.Description className="mt-1 text-sm text-muted-foreground">
                  {t.description}
                </ToastPrimitive.Description>
              )}
            </div>
            <ToastPrimitive.Close
              className="-m-1 inline-flex size-7 items-center justify-center rounded-sm text-muted-foreground hover:bg-muted"
              aria-label="Cerrar notificación"
            >
              <X className="size-4" aria-hidden="true" />
            </ToastPrimitive.Close>
          </ToastPrimitive.Root>
        )
      })}
      <ToastPrimitive.Viewport className="fixed right-0 bottom-0 z-100 flex w-full max-w-sm flex-col gap-2 p-4 outline-none" />
    </ToastPrimitive.Provider>
  )
}
