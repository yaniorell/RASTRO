import { useEffect, useRef, useState, type FormEvent } from 'react'
import { Menu } from 'lucide-react'
import { SearchBar } from '@/components/ui/search-bar'
import { toast } from '@/hooks/use-toast'
import type { OrganizacionSesion, UsuarioSesion } from '@/types/auth'
import type { DemoNotification } from '@/services/demo/session'
import { DashboardBreadcrumbs } from './dashboard-breadcrumbs'
import { NotificationsMenu } from './notifications-menu'
import { OrgSwitcher } from './org-switcher'
import { UserMenu } from './user-menu'

interface TopbarProps {
  user: UsuarioSesion
  organizations: OrganizacionSesion[]
  activeOrgId: number | null
  onOrgChange: (id: number) => void
  onLogout: () => void
  notifications: DemoNotification[]
  onOpenMobileNav: () => void
}

export function Topbar({
  user,
  organizations,
  activeOrgId,
  onOrgChange,
  onLogout,
  notifications,
  onOpenMobileNav,
}: TopbarProps) {
  const [query, setQuery] = useState('')
  const searchRef = useRef<HTMLFormElement>(null)

  // Atajo "/" para enfocar la búsqueda global (salvo si ya se está escribiendo).
  useEffect(() => {
    function onKey(e: KeyboardEvent) {
      const target = e.target as HTMLElement
      if (e.key !== '/' || target.closest('input, textarea, [contenteditable]')) return
      e.preventDefault()
      searchRef.current?.querySelector('input')?.focus()
    }
    window.addEventListener('keydown', onKey)
    return () => window.removeEventListener('keydown', onKey)
  }, [])

  function onSearch(e: FormEvent) {
    e.preventDefault()
    if (!query.trim()) return
    // PLACEHOLDER: la búsqueda global se implementará cuando los módulos expongan sus endpoints.
    toast({
      title: 'Búsqueda global en preparación',
      description: `Aún no está conectada a la API. Buscaste: «${query.trim()}».`,
      tone: 'info',
    })
  }

  return (
    <header className="sticky top-0 z-20 border-b border-border bg-background/85 backdrop-blur-md">
      <div className="flex h-(--topbar-height) items-center gap-2 px-4 sm:gap-3 sm:px-6 lg:px-8">
        <button
          type="button"
          onClick={onOpenMobileNav}
          className="-ml-1.5 inline-flex size-10 items-center justify-center rounded-sm text-foreground hover:bg-muted lg:hidden"
          aria-label="Abrir menú de navegación"
        >
          <Menu className="size-5" aria-hidden="true" />
        </button>

        {organizations.length > 0 && activeOrgId !== null && (
          <div className="hidden md:block">
            <OrgSwitcher
              organizations={organizations}
              activeId={activeOrgId}
              onChange={onOrgChange}
            />
          </div>
        )}

        <form ref={searchRef} onSubmit={onSearch} className="mx-auto w-full max-w-md">
          <SearchBar
            value={query}
            onChange={setQuery}
            label="Búsqueda global"
            placeholder="Buscar animales, reportes, campañas…"
            shortcutHint="/"
          />
        </form>

        <div className="flex items-center gap-1">
          <NotificationsMenu items={notifications} />
          <UserMenu user={user} onLogout={onLogout} />
        </div>
      </div>
      <div className="hidden border-t border-border/60 px-4 py-2 sm:px-6 md:block lg:px-8">
        <DashboardBreadcrumbs />
      </div>
    </header>
  )
}
