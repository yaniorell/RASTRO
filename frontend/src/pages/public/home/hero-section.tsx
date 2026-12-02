import { motion, useReducedMotion } from 'motion/react'
import { MapPinned } from 'lucide-react'
import { Button } from '@/components/ui/button'
import { FootprintTrail } from '@/components/shared/footprint-trail'
import { TopoPattern } from '@/components/shared/topo-pattern'
import { WildlifePhoto } from '@/components/shared/wildlife-photo'

const ease = [0.22, 1, 0.36, 1] as const

interface HeroSectionProps {
  onReport: () => void
}

/**
 * Hero asimétrico. Único momento de animación orquestada de la landing:
 * título → foto con forma de hoja → sendero de huellas que cruza hacia la foto.
 */
export function HeroSection({ onReport }: HeroSectionProps) {
  const reduce = useReducedMotion()
  const enter = (delay: number) =>
    reduce
      ? {}
      : {
          initial: { opacity: 0, y: 18 },
          animate: { opacity: 1, y: 0 },
          transition: { duration: 0.7, delay, ease },
        }

  return (
    <section aria-labelledby="hero-title" className="relative overflow-hidden pt-28 pb-20 lg:pt-36 lg:pb-28">
      <TopoPattern
        seed={0.9}
        rings={14}
        className="absolute -top-40 -left-56 -z-10 size-[56rem] text-leaf opacity-[0.16]"
      />

      <div className="container-page grid items-center gap-14 lg:grid-cols-12 lg:gap-8">
        <div className="relative z-10 lg:col-span-7">
          <motion.p
            {...enter(0)}
            className="inline-flex items-center gap-2 text-[0.9375rem] font-medium text-leaf-text"
          >
            <MapPinned className="size-4" aria-hidden="true" />
            Santa Cruz, Bolivia
          </motion.p>

          <motion.h1
            id="hero-title"
            {...enter(0.08)}
            className="mt-5 font-display text-[2.75rem] leading-[1.02] font-extrabold tracking-[-0.04em] text-primary sm:text-[3.5rem] xl:text-[4.25rem]"
          >
            Seguimos el rastro de la fauna que necesita volver al monte.
          </motion.h1>

          <motion.p
            {...enter(0.2)}
            className="mt-6 max-w-xl text-lg leading-relaxed text-foreground/80"
          >
            RASTRO une a los refugios que rescatan animales silvestres con las personas que los
            encuentran, los cuidan y quieren ayudar. Contra el tráfico, la caza furtiva y el
            encierro sin control.
          </motion.p>

          <motion.div {...enter(0.32)} className="mt-9 flex flex-col gap-3 sm:flex-row">
            <Button size="lg" onClick={onReport}>
              Reportar un animal en peligro
            </Button>
            <Button size="lg" variant="outline" asChild>
              <a href="#organizaciones">Conocer los refugios</a>
            </Button>
          </motion.div>
        </div>

        <div className="relative lg:col-span-5">
          {/* La foto es una gran hoja: dos esquinas muy redondeadas y dos casi rectas. */}
          <motion.div
            initial={reduce ? false : { opacity: 0, scale: 0.94, rotate: -2 }}
            animate={{ opacity: 1, scale: 1, rotate: 0 }}
            transition={{ duration: 1, delay: 0.15, ease }}
            className="relative ml-auto aspect-[4/5] w-full max-w-[34rem] sm:aspect-[5/5] lg:aspect-[4/5]"
          >
            <div className="absolute -inset-3 -z-10 translate-x-5 translate-y-5 rounded-[11rem_1.5rem_11rem_1.5rem] bg-accent-soft" />
            <WildlifePhoto
              photo="jaguar"
              priority
              showCredit
              className="size-full rounded-[11rem_1.5rem_11rem_1.5rem] shadow-lg"
            />
          </motion.div>
        </div>
      </div>

      {/* Sendero: nace bajo el texto y se adentra en la foto. */}
      <FootprintTrail
        delay={0.9}
        steps={11}
        size={26}
        stride={1.8}
        curve={[
          [3, 93],
          [26, 99],
          [44, 88],
          [60, 70],
        ]}
        className="absolute inset-0 hidden text-accent lg:block"
      />
    </section>
  )
}
