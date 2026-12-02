import { MapPin } from 'lucide-react'
import { Badge } from '@/components/ui/badge'
import { Reveal } from '@/components/shared/reveal'
import { SampleDataBadge } from '@/components/shared/sample-data-badge'
import { WildlifePhoto } from '@/components/shared/wildlife-photo'
import { cn } from '@/utils/cn'
import { demoStories, type DemoStory } from './demo-data'
import { SectionHeading } from './section-heading'

const etapaTone = { Rescate: 'warning', Rehabilitación: 'info', Liberación: 'leaf' } as const

function StoryMeta({ story }: { story: DemoStory }) {
  return (
    <div className="flex flex-wrap items-center gap-x-3 gap-y-2 text-sm text-muted-foreground">
      <Badge tone={etapaTone[story.etapa]} dot size="sm">
        {story.etapa}
      </Badge>
      <span className="inline-flex items-center gap-1">
        <MapPin className="size-3.5" aria-hidden="true" />
        {story.zona}
      </span>
      <span>{story.fecha}</span>
    </div>
  )
}

/** Historias en composición editorial: una principal grande y dos secundarias. */
export function StoriesSection() {
  const [main, ...rest] = demoStories
  return (
    <section id="historias" aria-labelledby="historias-title" className="scroll-mt-20 py-20 lg:py-28">
      <div className="container-page">
        <Reveal>
          <SectionHeading
            id="historias-title"
            title="Historias de rescate"
            intro="Mostramos solo la zona general: la ubicación exacta de un animal vulnerable no se publica."
            aside={<SampleDataBadge />}
          />
        </Reveal>

        <div className="mt-12 grid gap-10 lg:grid-cols-12 lg:gap-8">
          <Reveal className="lg:col-span-7">
            <article>
              <WildlifePhoto photo={main.photo} className="aspect-[16/11] rounded-xl" showCredit />
              <div className="mt-6">
                <StoryMeta story={main} />
                <h3 className="mt-3 font-display text-h2 font-extrabold tracking-[-0.025em]">
                  {main.titulo}
                </h3>
                <p className="mt-3 max-w-2xl text-lg leading-relaxed text-muted-foreground">
                  {main.resumen}
                </p>
              </div>
            </article>
          </Reveal>

          <div className="flex flex-col gap-8 lg:col-span-5 lg:border-l lg:border-border lg:pl-8">
            {rest.map((s, i) => (
              <Reveal key={s.id} delay={0.1 * (i + 1)}>
                <article
                  className={cn(
                    'grid grid-cols-[7.5rem_1fr] gap-5 sm:grid-cols-[10rem_1fr]',
                    i > 0 && 'border-t border-border pt-8',
                  )}
                >
                  <WildlifePhoto photo={s.photo} className="aspect-square rounded-[2.5rem_0.5rem_2.5rem_0.5rem]" />
                  <div className="min-w-0">
                    <StoryMeta story={s} />
                    <h3 className="mt-2.5 font-display text-lg leading-snug font-bold">{s.titulo}</h3>
                    <p className="mt-2 line-clamp-3 text-[0.9375rem] leading-relaxed text-muted-foreground">
                      {s.resumen}
                    </p>
                  </div>
                </article>
              </Reveal>
            ))}
          </div>
        </div>
      </div>
    </section>
  )
}
