import { Dialog as DialogPrimitive } from 'radix-ui'
import { X } from 'lucide-react'
import { Logo } from '@/components/shared/logo'
import { TopoPattern } from '@/components/shared/topo-pattern'
import type { Rol } from '@/types/domain'
import { SidebarNav } from './sidebar-nav'

interface MobileNavProps {
  open: boolean
  onOpenChange: (open: boolean) => void
  userRol: Rol
}

/** Menú lateral deslizante para móvil y tablet (< lg). Atrapa el foco y se cierra con Esc. */
export function MobileNav({ open, onOpenChange, userRol }: MobileNavProps) {
  return (
    <DialogPrimitive.Root open={open} onOpenChange={onOpenChange}>
      <DialogPrimitive.Portal>
        <DialogPrimitive.Overlay className="fixed inset-0 z-40 bg-surface-inverse/50 backdrop-blur-[2px] data-[state=closed]:animate-out data-[state=closed]:fade-out-0 data-[state=open]:animate-in data-[state=open]:fade-in-0 lg:hidden" />
        <DialogPrimitive.Content
          aria-describedby={undefined}
          className="fixed inset-y-0 left-0 z-50 flex w-[min(20rem,85vw)] flex-col overflow-hidden bg-surface-inverse text-on-inverse shadow-lg duration-(--duration-slow) data-[state=closed]:animate-out data-[state=closed]:slide-out-to-left data-[state=open]:animate-in data-[state=open]:slide-in-from-left lg:hidden"
        >
          <DialogPrimitive.Title className="sr-only">Menú de navegación</DialogPrimitive.Title>
          <TopoPattern
            seed={2.4}
            className="absolute -bottom-40 -left-24 size-[34rem] text-on-inverse opacity-[0.07]"
          />
          <div className="relative flex h-(--topbar-height) items-center justify-between px-5">
            <Logo inverse />
            <DialogPrimitive.Close
              className="inline-flex size-9 items-center justify-center rounded-sm text-on-inverse-muted hover:bg-on-inverse/5 hover:text-on-inverse focus-visible:outline-accent"
              aria-label="Cerrar menú"
            >
              <X className="size-5" aria-hidden="true" />
            </DialogPrimitive.Close>
          </div>
          <div className="relative flex-1 overflow-y-auto px-3.5 py-4">
            <SidebarNav userRol={userRol} onNavigate={() => onOpenChange(false)} />
          </div>
        </DialogPrimitive.Content>
      </DialogPrimitive.Portal>
    </DialogPrimitive.Root>
  )
}
