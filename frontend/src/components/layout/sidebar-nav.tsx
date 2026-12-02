import { NavLink } from 'react-router-dom'
import { LayoutDashboard, type LucideIcon } from 'lucide-react'
import { cn } from '@/utils/cn'
import { modules } from '@/routes/moduleRegistry'
import { PawPrint } from '@/components/shared/paw-print'
import { Tooltip } from '@/components/ui/tooltip'
import type { ModuleGroup } from '@/types/module'
import type { Rol } from '@/types/domain'

const GROUP_LABEL: Record<ModuleGroup, string> = {
  gestion: 'Gestión de fauna',
  comunidad: 'Comunidad',
  sistema: 'Sistema',
}
const GROUP_ORDER: ModuleGroup[] = ['gestion', 'comunidad', 'sistema']

interface SidebarNavProps {
  collapsed?: boolean
  userRol: Rol
  /** Se llama al elegir un enlace (cierra el menú móvil). */
  onNavigate?: () => void
}

interface ItemProps {
  to: string
  label: string
  icon: LucideIcon
  collapsed: boolean
  end?: boolean
  onNavigate?: () => void
}

function SidebarItem({ to, label, icon: Icon, collapsed, end, onNavigate }: ItemProps) {
  const link = (
    <NavLink
      to={to}
      end={end}
      onClick={onNavigate}
      aria-label={collapsed ? label : undefined}
      className={({ isActive }) =>
        cn(
          'group relative flex h-10 items-center gap-3 rounded-sm px-3 text-[0.9375rem] font-medium',
          'transition-colors duration-(--duration-base)',
          'focus-visible:outline-accent',
          isActive
            ? 'bg-on-inverse/10 text-on-inverse'
            : 'text-on-inverse-muted hover:bg-on-inverse/5 hover:text-on-inverse',
          collapsed && 'justify-center px-0',
        )
      }
    >
      {({ isActive }) => (
        <>
          {/* Indicador de ruta activa: una huella color arena. */}
          <PawPrint
            className={cn(
              'absolute top-1/2 -left-0.5 size-3 -translate-y-1/2 rotate-90 text-accent transition-[opacity,transform] duration-(--duration-slow)',
              isActive ? 'opacity-100' : '-translate-x-1 opacity-0',
            )}
          />
          <Icon className="size-[1.125rem] shrink-0" aria-hidden="true" />
          {!collapsed && <span className="truncate">{label}</span>}
        </>
      )}
    </NavLink>
  )
  return collapsed ? (
    <Tooltip content={label} side="right">
      {link}
    </Tooltip>
  ) : (
    link
  )
}

/** Navegación del panel: se arma sola a partir de los módulos registrados. */
export function SidebarNav({ collapsed = false, userRol, onNavigate }: SidebarNavProps) {
  const visible = modules.filter((m) => m.nav.some((n) => !n.roles || n.roles.includes(userRol)))
  // Un enlace exige coincidencia exacta si otro enlace "cuelga" de él
  // (p. ej. /rehabilitacion y /rehabilitacion/usuarios), para no marcar dos a la vez.
  const allLinks = visible.flatMap((m) => m.nav.map((n) => n.to))

  return (
    <nav aria-label="Navegación principal" className="flex flex-col gap-6">
      <ul className="flex flex-col gap-0.5">
        <li>
          <SidebarItem
            to="/dashboard"
            end
            label="Panel general"
            icon={LayoutDashboard}
            collapsed={collapsed}
            onNavigate={onNavigate}
          />
        </li>
      </ul>

      {GROUP_ORDER.map((group) => {
        const items = visible.flatMap((m) =>
          m.nav.filter(
            (n) => (n.group ?? m.group) === group && (!n.roles || n.roles.includes(userRol)),
          ),
        )
        if (items.length === 0) return null
        return (
          <div key={group}>
            {collapsed ? (
              <div className="mx-3 mb-2 h-px bg-on-inverse/10" aria-hidden="true" />
            ) : (
              <p className="mb-2 px-3 text-xs font-medium text-on-inverse-muted/80">
                {GROUP_LABEL[group]}
              </p>
            )}
            <ul className="flex flex-col gap-0.5">
              {items.map((item) => (
                <li key={item.to}>
                  <SidebarItem
                    to={item.to}
                    end={allLinks.some((to) => to.startsWith(`${item.to}/`))}
                    label={item.label}
                    icon={item.icon}
                    collapsed={collapsed}
                    onNavigate={onNavigate}
                  />
                </li>
              ))}
            </ul>
          </div>
        )
      })}
    </nav>
  )
}
