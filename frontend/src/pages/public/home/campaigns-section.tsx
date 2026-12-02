import { CalendarRange, HandHeart, Megaphone } from 'lucide-react'
import { Badge } from '@/components/ui/badge'
import { Notification } from '@/components/ui/notification'
import { Reveal } from '@/components/shared/reveal'
import { SampleDataBadge } from '@/components/shared/sample-data-badge'
import { cn } from '@/utils/cn'
import { demoCampaigns } from './demo-data'
import { SectionHeading } from './section-heading'

export function CampaignsSection() {
  return (
    <section id="campanas" aria-labelledby="campanas-title" className="scroll-mt-20 pb-20 lg:pb-28">
      <div className="container-page">
        <Reveal>
          <SectionHeading
            id="campanas-title"
            title="Campañas activas"
            intro="Para informar y para reunir lo que los refugios necesitan día a día."
            aside={<SampleDataBadge />}
          />
        </Reveal>

        <div className="mt-12 grid gap-5 md:grid-cols-2">
          {demoCampaigns.map((c, i) => {
            const isAwareness = c.tipo === 'Concientización'
            const Icon = isAwareness ? Megaphone : HandHeart
            return (
              <Reveal key={c.id} delay={i * 0.1}>
                <article
                  className={cn(
                    'flex h-full flex-col rounded-xl p-8 sm:p-10',
                    isAwareness ? 'bg-accent-soft' : 'border border-border bg-surface',
                  )}
                >
                  <div className="flex items-center justify-between gap-3">
                    <Badge tone={isAwareness ? 'sand' : 'leaf'}>
                      <Icon className="size-3.5" aria-hidden="true" />
                      {c.tipo}
                    </Badge>
                    <span className="inline-flex items-center gap-1.5 text-sm text-muted-foreground">
                      <CalendarRange className="size-4" aria-hidden="true" />
                      {c.desde} al {c.hasta}
                    </span>
                  </div>
                  <h3 className="mt-6 font-display text-h2 font-extrabold tracking-[-0.025em] text-primary">
                    {c.titulo}
                  </h3>
                  <p className="mt-3 leading-relaxed text-foreground/80">{c.descripcion}</p>
                  {c.necesidades && (
                    <div className="mt-6">
                      <p className="text-sm font-medium">Qué se necesita</p>
                      <ul className="mt-3 flex flex-wrap gap-2">
                        {c.necesidades.map((n) => (
                          <li key={n} className="rounded-[10px_3px_10px_3px] bg-muted px-3 py-1.5 text-sm">
                            {n}
                          </li>
                        ))}
                      </ul>
                    </div>
                  )}
                </article>
              </Reveal>
            )
          })}
        </div>

        <Reveal>
          <Notification tone="info" title="RASTRO no recibe dinero" className="mt-6">
            Las donaciones se hacen directamente por los canales oficiales de cada organización:
            sus cuentas, enlaces o códigos QR publicados en su perfil.
          </Notification>
        </Reveal>
      </div>
    </section>
  )
}
