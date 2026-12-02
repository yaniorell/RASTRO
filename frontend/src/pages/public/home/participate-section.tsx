import { HandHeart, Siren, UsersRound } from 'lucide-react'
import { Badge } from '@/components/ui/badge'
import { Button } from '@/components/ui/button'
import { Reveal } from '@/components/shared/reveal'
import { WildlifePhoto } from '@/components/shared/wildlife-photo'
import { SectionHeading } from './section-heading'

interface ParticipateSectionProps {
  onReport: () => void
}

export function ParticipateSection({ onReport }: ParticipateSectionProps) {
  return (
    <section id="participa" aria-labelledby="participa-title" className="scroll-mt-20 py-20 lg:py-28">
      <div className="container-page grid items-center gap-12 lg:grid-cols-12">
        <Reveal className="order-2 lg:order-1 lg:col-span-5">
          <WildlifePhoto
            photo="voluntarios"
            className="aspect-[4/5] rounded-[1.5rem_9rem_1.5rem_9rem]"
            showCredit
          />
        </Reveal>

        <div className="order-1 lg:order-2 lg:col-span-7">
          <Reveal>
            <SectionHeading
              id="participa-title"
              title="Tú también dejas huella"
              intro="No hace falta ser veterinario. Hay tres formas de ayudar, y la primera puede salvar una vida hoy."
            />
          </Reveal>

          <ul className="mt-10 flex flex-col divide-y divide-border border-y border-border">
            <Reveal as="li" className="flex flex-col gap-4 py-6 sm:flex-row sm:items-center">
                <Siren className="size-6 shrink-0 text-danger" aria-hidden="true" />
                <div className="flex-1">
                  <h3 className="font-display text-lg font-bold">Reporta un animal en peligro</h3>
                  <p className="mt-1 text-muted-foreground">
                    Herido, en venta, encerrado o fuera de su hábitat. Indica la zona general.
                  </p>
                </div>
                <Button onClick={onReport}>Reportar ahora</Button>
              </Reveal>
            <Reveal as="li" delay={0.08} className="flex flex-col gap-4 py-6 sm:flex-row sm:items-center">
                <UsersRound className="size-6 shrink-0 text-leaf-text" aria-hidden="true" />
                <div className="flex-1">
                  <h3 className="font-display text-lg font-bold">Hazte voluntario</h3>
                  <p className="mt-1 text-muted-foreground">
                    Alimentación, mantenimiento de recintos, educación ambiental.
                  </p>
                </div>
                <Badge tone="outline">Inscripciones próximamente</Badge>
              </Reveal>
            <Reveal as="li" delay={0.16} className="flex flex-col gap-4 py-6 sm:flex-row sm:items-center">
                <HandHeart className="size-6 shrink-0 text-accent-text" aria-hidden="true" />
                <div className="flex-1">
                  <h3 className="font-display text-lg font-bold">Apoya a un refugio</h3>
                  <p className="mt-1 text-muted-foreground">
                    Lleva insumos de las campañas activas o dona por los canales oficiales de cada
                    organización.
                  </p>
                </div>
                <Button variant="outline" asChild>
                  <a href="#campanas">Ver campañas</a>
                </Button>
              </Reveal>
          </ul>
        </div>
      </div>
    </section>
  )
}
