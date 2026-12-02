import { Bird, HeartPulse, Megaphone, Trees } from 'lucide-react'
import { Reveal } from '@/components/shared/reveal'
import { PawPrint } from '@/components/shared/paw-print'

/* El recorrido de un animal SÍ es una secuencia, por eso aquí va numerado. */
const steps = [
  {
    icon: Megaphone,
    title: 'Alguien lo reporta',
    text: 'Una persona ve un animal herido, en venta o fuera de lugar y lo reporta con la zona general.',
  },
  {
    icon: Bird,
    title: 'Un equipo lo rescata',
    text: 'Personal autorizado revisa el reporte y decide si corresponde un rescate. No todo reporte termina en ingreso.',
  },
  {
    icon: HeartPulse,
    title: 'Se recupera',
    text: 'Atención veterinaria, alimentación y un recinto adecuado. Esta información es privada del refugio.',
  },
  {
    icon: Trees,
    title: 'Vuelve a su hábitat',
    text: 'Cuando es posible, se libera. Si no, se busca el mejor destino final con las autoridades.',
  },
]

export function MissionSection() {
  return (
    <section id="mision" aria-labelledby="mision-title" className="scroll-mt-20 py-20 lg:py-28">
      <div className="container-page grid gap-12 lg:grid-cols-12">
        <Reveal className="lg:col-span-5">
          <h2
            id="mision-title"
            className="font-display text-[2rem] leading-[1.1] font-extrabold tracking-[-0.03em] text-primary sm:text-h1"
          >
            Un zoológico mal gestionado no es un refugio.
          </h2>
          <div className="mt-6 space-y-4 text-lg leading-relaxed text-muted-foreground">
            <p>
              Los refugios de rescate existen para que cada animal tenga una salida, no para
              exhibirlo. Pero trabajan solos, con poca visibilidad y sin una forma ordenada de
              recibir la ayuda que la gente quiere dar.
            </p>
            <p>RASTRO ordena ese camino, desde el primer aviso hasta el regreso al monte.</p>
          </div>
        </Reveal>

        <ol className="relative grid gap-4 sm:grid-cols-2 lg:col-span-7 lg:gap-5">
          {steps.map((s, i) => (
            <Reveal
              as="li"
              key={s.title}
              delay={i * 0.08}
              className="relative h-full rounded-lg border border-border bg-surface p-6"
            >
                <div className="flex items-center justify-between">
                  <span className="inline-flex size-11 items-center justify-center rounded-[14px_4px_14px_4px] bg-muted text-primary">
                    <s.icon className="size-5" aria-hidden="true" />
                  </span>
                  <span className="flex items-center gap-1 font-display text-sm font-bold text-accent-text tabular">
                    <PawPrint className="size-3.5 rotate-90" />
                    Paso {i + 1}
                  </span>
                </div>
                <h3 className="mt-5 font-display text-lg font-bold">{s.title}</h3>
                <p className="mt-2 text-[0.9375rem] leading-relaxed text-muted-foreground">{s.text}</p>
            </Reveal>
          ))}
        </ol>
      </div>
    </section>
  )
}
