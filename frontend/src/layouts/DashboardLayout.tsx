import { useState } from 'react'
import { Outlet, useLocation } from 'react-router-dom'
import { motion, useReducedMotion } from 'motion/react'
import { NavigationProgress } from '@/components/shared/navigation-progress'
import { cn } from '@/utils/cn'
import { usePersistentState } from '@/hooks/use-persistent-state'
import { Sidebar } from '@/components/layout/sidebar'
import { MobileNav } from '@/components/layout/mobile-nav'
import { Topbar } from '@/components/layout/topbar'
import { demoNotifications, demoOrganizations, demoUser } from '@/services/demo/session'

/** Esqueleto del sistema privado: sidebar + topbar + área de contenido. */
export default function DashboardLayout() {
  const [collapsed, setCollapsed] = usePersistentState('rastro:sidebar-collapsed', false)
  const [mobileOpen, setMobileOpen] = useState(false)
  const [activeOrgId, setActiveOrgId] = useState(demoOrganizations[0].idOrganizacion)
  const { pathname } = useLocation()
  const reduceMotion = useReducedMotion()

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
        userRol={demoUser.rol}
      />
      <MobileNav open={mobileOpen} onOpenChange={setMobileOpen} userRol={demoUser.rol} />

      <div
        className={cn(
          'flex min-h-dvh flex-col transition-[padding] duration-(--duration-slow) ease-out',
          collapsed ? 'lg:pl-(--sidebar-width-collapsed)' : 'lg:pl-(--sidebar-width)',
        )}
      >
        <Topbar
          user={demoUser}
          organizations={demoOrganizations}
          activeOrgId={activeOrgId}
          onOrgChange={setActiveOrgId}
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
            <Outlet />
          </motion.div>
        </main>
      </div>
    </div>
  )
}
