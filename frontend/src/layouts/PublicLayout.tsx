import { useEffect } from 'react'
import { Outlet, useLocation } from 'react-router-dom'
import { NavigationProgress } from '@/components/shared/navigation-progress'
import { PublicNavbar } from '@/components/layout/public-navbar'
import { PublicFooter } from '@/components/layout/public-footer'

/** Esqueleto del sitio público: navbar + contenido + footer. */
export default function PublicLayout() {
  const { hash } = useLocation()

  // Lleva a la sección del ancla (/#campanas) también al llegar desde otra ruta.
  useEffect(() => {
    if (hash) document.getElementById(hash.slice(1))?.scrollIntoView()
  }, [hash])

  return (
    <div className="flex min-h-dvh flex-col">
      <NavigationProgress />
      <a
        href="#contenido"
        className="fixed top-2 left-2 z-100 -translate-y-20 rounded-sm bg-primary px-4 py-2 text-primary-foreground focus:translate-y-0"
      >
        Saltar al contenido
      </a>
      <PublicNavbar />
      <main id="contenido" tabIndex={-1} className="flex-1 outline-none">
        <Outlet />
      </main>
      <PublicFooter />
    </div>
  )
}
