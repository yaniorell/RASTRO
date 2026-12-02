import { Link } from 'react-router-dom'
import { Logo } from '@/components/shared/logo'
import { FootprintTrail } from '@/components/shared/footprint-trail'
import { TopoPattern } from '@/components/shared/topo-pattern'
import { PUBLIC_LINKS } from './public-links'

const commitments = [
  'Las ubicaciones exactas de animales vulnerables no se publican; mostramos solo la zona general.',
  'Las fotografías sensibles de rescates no se muestran en el espacio público.',
  'RASTRO no recibe ni administra dinero: las donaciones van directo a los canales oficiales de cada organización.',
]

export function PublicFooter() {
  return (
    <footer className="relative overflow-hidden bg-surface-inverse text-on-inverse">
      <TopoPattern
        seed={0.6}
        rings={12}
        className="absolute -top-48 -right-40 size-[44rem] text-on-inverse opacity-[0.06]"
      />
      <FootprintTrail
        animate={false}
        steps={9}
        size={16}
        curve={[
          [2, 70],
          [25, 20],
          [60, 95],
          [98, 30],
        ]}
        className="absolute inset-x-0 top-0 h-24 text-on-inverse/10"
      />

      <div className="container-page relative grid gap-12 pt-20 pb-10 md:grid-cols-12">
        <div className="md:col-span-5">
          <Logo inverse />
          <p className="mt-5 max-w-sm leading-relaxed text-on-inverse-muted">
            Una red que conecta a los refugios y organizaciones de rescate de fauna silvestre de
            Santa Cruz, Bolivia, con las personas que quieren ayudarlos.
          </p>
        </div>

        <nav aria-label="Pie de página" className="md:col-span-3">
          <p className="font-display font-bold">Explora</p>
          <ul className="mt-4 space-y-2.5">
            {PUBLIC_LINKS.map((l) => (
              <li key={l.href}>
                <a
                  href={l.href}
                  className="rounded-xs text-on-inverse-muted transition-colors hover:text-on-inverse focus-visible:outline-accent"
                >
                  {l.label}
                </a>
              </li>
            ))}
            <li>
              <Link
                to="/dashboard"
                className="rounded-xs text-on-inverse-muted transition-colors hover:text-on-inverse focus-visible:outline-accent"
              >
                Panel de gestión
              </Link>
            </li>
          </ul>
        </nav>

        <div className="md:col-span-4">
          <p className="font-display font-bold">Nuestros compromisos</p>
          <ul className="mt-4 space-y-3 text-sm leading-relaxed text-on-inverse-muted">
            {commitments.map((c) => (
              <li key={c} className="flex gap-2.5">
                <span className="mt-2 size-1.5 shrink-0 rounded-full bg-accent" aria-hidden="true" />
                {c}
              </li>
            ))}
          </ul>
        </div>
      </div>

      <div className="container-page relative flex flex-col gap-2 border-t border-on-inverse/10 py-6 text-[0.8125rem] text-on-inverse-muted sm:flex-row sm:justify-between">
        <p>© 2026 RASTRO. Proyecto académico de Base de Datos.</p>
        <p>Fotografías de licencia libre; créditos en el repositorio.</p>
      </div>
    </footer>
  )
}
