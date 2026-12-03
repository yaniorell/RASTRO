import { useState } from 'react'
import { Navigate, Outlet, useLocation, useNavigate } from 'react-router-dom'
import { motion, useReducedMotion } from 'motion/react'
import { NavigationProgress } from '@/components/shared/navigation-progress'
import { cn } from '@/utils/cn'
import { usePersistentState } from '@/hooks/use-persistent-state'
import { Sidebar } from '@/components/layout/sidebar'
import { MobileNav } from '@/components/layout/mobile-nav'
import { Topbar } from '@/components/layout/topbar'
import { demoNotifications } from '@/services/demo/session'
import { clearSession, getSession, updateActiveOrganization } from '@/services/auth/session'

/** Esqueleto del sistema privado: sidebar + topbar + área de contenido. */
export default function DashboardLayout() {
  const [collapsed, setCollapsed] = usePersistentState('rastro:sidebar-collapsed', false)
  const [mobileOpen, setMobileOpen] = useState(false)
  const [session, setSession] = useState(getSession)
  const { pathname } = useLocation()
  const navigate = useNavigate()
  const reduceMotion = useReducedMotion()

  if (!session) return <Navigate to="/login" replace />

  function handleOrganizationChange(id: number) {
    const currentSession = getSession()
    if (!currentSession) {
      navigate('/login', { replace: true })
      return
    }
    setSession(updateActiveOrganization(currentSession, id))
  }

  function handleLogout() {
    clearSession()
    navigate('/login', { replace: true })
  }

  return (
    <div className="min-h-dvh bg-background">
      <NavigationProgress />
      <a
        href="#contenido"
        className="fixed top-2 left-2 z-100 -translate-y-20 rounded-sm bg-primary px-4 py-2 text-primary-foreground focus:translate-y-0"
      >
        Saltar al contenido
      </a>

      <Sidebar
        collapsed={collapsed}
        onToggle={() => setCollapsed((c) => !c)}
        userRol={session.usuario.rol}
      />
      <MobileNav open={mobileOpen} onOpenChange={setMobileOpen} userRol={session.usuario.rol} />

      <div
        className={cn(
          'flex min-h-dvh flex-col transition-[padding] duration-(--duration-slow) ease-out',
          collapsed ? 'lg:pl-(--sidebar-width-collapsed)' : 'lg:pl-(--sidebar-width)',
        )}
      >
        <Topbar
          user={session.usuario}
          organizations={session.usuario.organizaciones}
          activeOrgId={session.usuario.idOrganizacion}
          onOrgChange={handleOrganizationChange}
          onLogout={handleLogout}
          notifications={demoNotifications}
          onOpenMobileNav={() => setMobileOpen(true)}
        />
        <main id="contenido" tabIndex={-1} className="flex-1 outline-none">
          {/* Transición suave al cambiar de página (se omite con movimiento reducido). */}
          <motion.div
            key={pathname}
            initial={reduceMotion ? false : { opacity: 0, y: 8 }}
            animate={{ opacity: 1, y: 0 }}
            transition={{ duration: 0.28, ease: [0.22, 1, 0.36, 1] }}
            className="mx-auto w-full max-w-[90rem] px-4 py-6 sm:px-6 sm:py-8 lg:px-8"
          >
            <Outlet context={{ user: session.usuario }} />
          </motion.div>
        </main>
      </div>
    </div>
  )
}
