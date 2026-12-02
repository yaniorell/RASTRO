import { useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import { Dialog as DialogPrimitive } from 'radix-ui'
import { Menu, X } from 'lucide-react'
import { cn } from '@/utils/cn'
import { Logo } from '@/components/shared/logo'
import { Button } from '@/components/ui/button'
import { PUBLIC_LINKS } from './public-links'

/** Navbar del sitio público: transparente sobre el hero y sólida al hacer scroll. */
export function PublicNavbar() {
  const [scrolled, setScrolled] = useState(false)
  const [open, setOpen] = useState(false)

  useEffect(() => {
    const onScroll = () => setScrolled(window.scrollY > 24)
    onScroll()
    window.addEventListener('scroll', onScroll, { passive: true })
    return () => window.removeEventListener('scroll', onScroll)
  }, [])

  return (
    <header
      className={cn(
        'fixed inset-x-0 top-0 z-40 transition-[background-color,box-shadow,backdrop-filter] duration-(--duration-slow)',
        scrolled ? 'bg-background/90 shadow-sm backdrop-blur-md' : 'bg-transparent',
      )}
    >
      <div className="container-page flex h-18 items-center justify-between gap-6">
        <Link to="/" className="rounded-sm" aria-label="RASTRO, ir al inicio">
          <Logo />
        </Link>

        <nav aria-label="Secciones" className="hidden lg:block">
          <ul className="flex items-center gap-1">
            {PUBLIC_LINKS.map((l) => (
              <li key={l.href}>
                <a
                  href={l.href}
                  className="relative rounded-sm px-3 py-2 text-[0.9375rem] font-medium text-foreground/80 transition-colors hover:text-primary"
                >
                  {l.label}
                </a>
              </li>
            ))}
          </ul>
        </nav>

        <div className="hidden items-center gap-2 lg:flex">
          <Button asChild variant="ghost" size="sm">
            <Link to="/dashboard">Panel de gestión</Link>
          </Button>
          <Button asChild size="sm">
            <a href="/#participa">Reportar un animal</a>
          </Button>
        </div>

        <DialogPrimitive.Root open={open} onOpenChange={setOpen}>
          <DialogPrimitive.Trigger
            className="inline-flex size-10 items-center justify-center rounded-sm hover:bg-muted lg:hidden"
            aria-label="Abrir menú"
          >
            <Menu className="size-5" aria-hidden="true" />
          </DialogPrimitive.Trigger>
          <DialogPrimitive.Portal>
            <DialogPrimitive.Overlay className="fixed inset-0 z-40 bg-surface-inverse/40 data-[state=open]:animate-in data-[state=open]:fade-in-0" />
            <DialogPrimitive.Content
              aria-describedby={undefined}
              className="fixed inset-x-3 top-3 z-50 rounded-lg bg-surface p-5 shadow-lg data-[state=open]:animate-in data-[state=open]:fade-in-0 data-[state=open]:slide-in-from-top-4"
            >
              <div className="flex items-center justify-between">
                <DialogPrimitive.Title asChild>
                  <span>
                    <Logo />
                  </span>
                </DialogPrimitive.Title>
                <DialogPrimitive.Close
                  className="inline-flex size-10 items-center justify-center rounded-sm hover:bg-muted"
                  aria-label="Cerrar menú"
                >
                  <X className="size-5" aria-hidden="true" />
                </DialogPrimitive.Close>
              </div>
              <nav aria-label="Secciones" className="mt-4">
                <ul className="flex flex-col">
                  {PUBLIC_LINKS.map((l) => (
                    <li key={l.href}>
                      <a
                        href={l.href}
                        onClick={() => setOpen(false)}
                        className="block rounded-sm px-3 py-3 font-display text-lg font-semibold hover:bg-muted"
                      >
                        {l.label}
                      </a>
                    </li>
                  ))}
                </ul>
              </nav>
              <div className="mt-4 grid gap-2 border-t border-border pt-4">
                <Button asChild>
                  <a href="/#participa" onClick={() => setOpen(false)}>
                    Reportar un animal
                  </a>
                </Button>
                <Button asChild variant="outline">
                  <Link to="/dashboard">Panel de gestión</Link>
                </Button>
              </div>
            </DialogPrimitive.Content>
          </DialogPrimitive.Portal>
        </DialogPrimitive.Root>
      </div>
    </header>
  )
}
