import { Bell } from 'lucide-react'
import { cn } from '@/utils/cn'
import { Badge } from '@/components/ui/badge'
import {
  DropdownMenu,
  DropdownMenuContent,
  DropdownMenuSeparator,
  DropdownMenuTrigger,
} from '@/components/ui/dropdown-menu'
import type { DemoNotification } from '@/services/demo/session'

export function NotificationsMenu({ items }: { items: DemoNotification[] }) {
  const unread = items.filter((n) => n.unread).length
  return (
    <DropdownMenu>
      <DropdownMenuTrigger
        className="relative inline-flex size-10 items-center justify-center rounded-sm text-muted-foreground transition-colors hover:bg-muted hover:text-foreground data-[state=open]:bg-muted"
        aria-label={unread ? `Notificaciones: ${unread} sin leer` : 'Notificaciones'}
      >
        <Bell className="size-5" aria-hidden="true" />
        {unread > 0 && (
          <span
            className="absolute top-2 right-2 size-2.5 rounded-full bg-danger ring-2 ring-background"
            aria-hidden="true"
          />
        )}
      </DropdownMenuTrigger>
      <DropdownMenuContent className="w-[min(22rem,calc(100vw-2rem))] p-0">
        <div className="flex items-center justify-between px-4 py-3">
          <p className="font-display text-sm font-bold">Notificaciones</p>
          <Badge tone="sand" size="sm">
            Ejemplo
          </Badge>
        </div>
        <DropdownMenuSeparator className="mx-0 my-0" />
        {/* Lista informativa: todavía no hay vista de detalle, así que no son elementos clicables. */}
        <ul className="p-1.5">
          {items.map((n) => (
            <li key={n.id} className="flex items-start gap-3 rounded-sm px-2.5 py-2.5 text-sm">
              <span
                className={cn(
                  'mt-1.5 size-2 shrink-0 rounded-full',
                  n.unread ? 'bg-primary' : 'bg-transparent',
                )}
                aria-hidden="true"
              />
              <span className="flex flex-col gap-0.5">
                <span className={cn('leading-snug', n.unread && 'font-medium')}>
                  {n.title}
                  {n.unread && <span className="sr-only"> (sin leer)</span>}
                </span>
                <span className="text-xs text-muted-foreground">{n.time}</span>
              </span>
            </li>
          ))}
        </ul>
        <DropdownMenuSeparator className="mx-0 my-0" />
        <p className="px-4 py-3 text-xs text-muted-foreground">
          El centro de notificaciones se conectará con la API en una próxima etapa.
        </p>
      </DropdownMenuContent>
    </DropdownMenu>
  )
}
