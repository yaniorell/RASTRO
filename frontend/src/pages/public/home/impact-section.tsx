import { FootprintTrail } from '@/components/shared/footprint-trail'
import { Reveal } from '@/components/shared/reveal'
import { SampleDataBadge } from '@/components/shared/sample-data-badge'
import { demoImpact } from './demo-data'

/** Cifras de impacto sobre la banda oscura, conectadas por un sendero de huellas. */
export function ImpactSection() {
  return (
    <section aria-labelledby="impacto-title" className="relative overflow-hidden bg-primary py-20 text-on-inverse lg:py-24">
      <FootprintTrail
        animate={false}
        steps={18}
        size={18}
        curve={[
          [-3, 72],
          [30, 30],
          [65, 95],
          [103, 40],
        ]}
        className="absolute inset-0 text-on-inverse/[0.08]"
      />
      <div className="container-page relative">
        <div className="flex flex-wrap items-center justify-between gap-4">
          <h2 id="impacto-title" className="font-display text-h3 font-bold">
            Lo que la red ha logrado
          </h2>
          <SampleDataBadge />
        </div>
        <dl className="mt-10 grid grid-cols-2 gap-x-6 gap-y-10 lg:grid-cols-4">
          {demoImpact.map((d, i) => (
            <Reveal
              key={d.texto}
              delay={i * 0.08}
              className="flex flex-col border-t border-on-inverse/20 pt-5"
            >
              {/* dt/dd en orden semántico; visualmente la cifra va primero. */}
              <dt className="order-2 mt-3 max-w-[14rem] text-on-inverse-muted">{d.texto}</dt>
              <dd className="order-1 font-display text-[2.75rem] leading-none font-extrabold tracking-[-0.04em] text-accent tabular sm:text-[3.5rem]">
                {d.valor}
              </dd>
            </Reveal>
          ))}
        </dl>
      </div>
    </section>
  )
}
