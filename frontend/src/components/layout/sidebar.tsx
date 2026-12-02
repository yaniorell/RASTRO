import { Link } from 'react-router-dom'
import { PanelLeftClose, PanelLeftOpen } from 'lucide-react'
import { cn } from '@/utils/cn'
import { Logo } from '@/components/shared/logo'
import { TopoPattern } from '@/components/shared/topo-pattern'
import { Tooltip } from '@/components/ui/tooltip'
import type { Rol } from '@/types/domain'
import { SidebarNav } from './sidebar-nav'

interface SidebarProps {
  collapsed: boolean
  onToggle: () => void
  userRol: Rol
}

/** Sidebar de escritorio (≥ lg). En pantallas menores se usa MobileNav. */
export function Sidebar({ collapsed, onToggle, userRol }: SidebarProps) {
  return (
    <aside
      className={cn(
        'fixed inset-y-0 left-0 z-30 hidden flex-col overflow-hidden bg-surface-inverse text-on-inverse lg:flex',
        'transition-[width] duration-(--duration-slow) ease-out',
        collapsed ? 'w-(--sidebar-width-collapsed)' : 'w-(--sidebar-width)',
      )}
    >
      <TopoPattern
        seed={2.4}
        className="absolute -bottom-40 -left-24 size-[34rem] text-on-inverse opacity-[0.07]"
      />

      <div
        className={cn(
          'relative flex h-(--topbar-height) shrink-0 items-center',
          collapsed ? 'justify-center' : 'px-5',
        )}
      >
        <Link to="/dashboard" className="rounded-sm focus-visible:outline-accent">
          <Logo inverse compact={collapsed} />
        </Link>
      </div>

      <div className={cn('relative flex-1 overflow-y-auto py-4', collapsed ? 'px-3' : 'px-3.5')}>
        <SidebarNav collapsed={collapsed} userRol={userRol} />
      </div>

      <div className={cn('relative border-t border-on-inverse/10 p-3', collapsed && 'flex justify-center')}>
        <Tooltip content={collapsed ? 'Expandir menú' : 'Contraer menú'} side="right">
          <button
            type="button"
            onClick={onToggle}
            aria-expanded={!collapsed}
            aria-label={collapsed ? 'Expandir menú lateral' : 'Contraer menú lateral'}
            className="inline-flex h-9 items-center gap-2.5 rounded-sm px-2.5 text-sm text-on-inverse-muted transition-colors hover:bg-on-inverse/5 hover:text-on-inverse focus-visible:outline-accent"
          >
            {collapsed ? (
              <PanelLeftOpen className="size-[1.125rem]" aria-hidden="true" />
            ) : (
              <>
                <PanelLeftClose className="size-[1.125rem]" aria-hidden="true" />
                <span>Contraer</span>
              </>
            )}
          </button>
        </Tooltip>
      </div>
    </aside>
  )
}
