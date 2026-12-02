import { Building2, MapPin, ShieldCheck } from 'lucide-react'
import { Badge } from '@/components/ui/badge'
import { Reveal } from '@/components/shared/reveal'
import { SampleDataBadge } from '@/components/shared/sample-data-badge'
import { TopoPattern } from '@/components/shared/topo-pattern'
import { demoOrgs } from './demo-data'
import { SectionHeading } from './section-heading'

const reviewSteps = [
  { tone: 'warning', label: 'Pendiente', text: 'La organización envía sus datos y documentos.' },
  { tone: 'info', label: 'En revisión', text: 'El equipo de la plataforma verifica que sea un refugio legítimo.' },
  { tone: 'leaf', label: 'Aprobada', text: 'Aparece aquí como aliada y puede publicar.' },
] as const

export function OrganizationsSection() {
  const org = demoOrgs[0]
  return (
    <section
      id="organizaciones"
      aria-labelledby="org-title"
      className="scroll-mt-20 bg-surface-sunken py-20 lg:py-28"
    >
      <div className="container-page">
        <Reveal>
          <SectionHeading
            id="org-title"
            title="Refugios aliados"
            intro="Comenzamos con una organización piloto. Cada nueva organización pasa por una revisión antes de sumarse."
            aside={<SampleDataBadge />}
          />
        </Reveal>

        <div className="mt-12 grid gap-5 lg:grid-cols-12">
          <Reveal className="lg:col-span-7">
            <article className="relative h-full overflow-hidden rounded-xl bg-surface-inverse p-8 text-on-inverse sm:p-10">
              <TopoPattern
                seed={3.1}
                className="absolute -right-32 -bottom-32 size-[30rem] text-on-inverse opacity-[0.09]"
              />
              <div className="relative">
                <div className="flex flex-wrap items-center gap-3">
                  <span className="inline-flex size-14 items-center justify-center rounded-[18px_5px_18px_5px] bg-accent text-primary">
                    <Building2 className="size-6" aria-hidden="true" />
                  </span>
                  {org.piloto && (
                    <Badge tone="sand" size="sm">
                      Organización piloto
                    </Badge>
                  )}
                </div>
                <h3 className="mt-6 font-display text-h2 font-extrabold">{org.nombre}</h3>
                <p className="mt-2 flex items-center gap-1.5 text-on-inverse-muted">
                  <MapPin className="size-4" aria-hidden="true" />
                  {org.zona}
                </p>
                <p className="mt-5 max-w-lg leading-relaxed text-on-inverse/85">{org.enfoque}</p>
                <ul className="mt-6 flex flex-wrap gap-2" aria-label="Fauna que atiende">
                  {org.especies.map((e) => (
                    <li
                      key={e}
                      className="rounded-[10px_3px_10px_3px] border border-on-inverse/20 px-2.5 py-1 text-xs"
                    >
                      {e}
                    </li>
                  ))}
                </ul>
              </div>
            </article>
          </Reveal>

          <Reveal className="lg:col-span-5" delay={0.1}>
            <article className="h-full rounded-xl border border-border bg-surface p-8 sm:p-10">
              <ShieldCheck className="size-7 text-leaf-text" aria-hidden="true" />
              <h3 className="mt-5 font-display text-h3 font-bold">¿Tu organización rescata fauna?</h3>
              <p className="mt-2 leading-relaxed text-muted-foreground">
                Así es el proceso para aparecer como aliada en RASTRO:
              </p>
              <ol className="mt-6 space-y-4">
                {reviewSteps.map((s) => (
                  <li key={s.label} className="flex items-start gap-3">
                    <Badge tone={s.tone} dot size="sm" className="mt-0.5 w-24 justify-center">
                      {s.label}
                    </Badge>
                    <span className="text-[0.9375rem]">{s.text}</span>
                  </li>
                ))}
              </ol>
              <p className="mt-6 border-t border-border pt-5 text-sm text-muted-foreground">
                El registro de organizaciones estará disponible pronto.
              </p>
            </article>
          </Reveal>
        </div>
      </div>
    </section>
  )
}
