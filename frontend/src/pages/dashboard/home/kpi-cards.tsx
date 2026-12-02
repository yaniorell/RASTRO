import { ArrowDownRight, ArrowUpRight, Minus } from 'lucide-react'
import { cn } from '@/utils/cn'
import { Card } from '@/components/ui/card'
import { kpis, type Kpi } from './demo-data'

function Delta({ kpi }: { kpi: Kpi }) {
  if (kpi.delta === 0) {
    return (
      <span className="inline-flex items-center gap-1 text-muted-foreground">
        <Minus className="size-3.5" aria-hidden="true" /> Sin cambios
      </span>
    )
  }
  const up = kpi.delta > 0
  const good = up === kpi.higherIsBetter
  const Icon = up ? ArrowUpRight : ArrowDownRight
  return (
    <span className={cn('inline-flex items-center gap-0.5 font-medium', good ? 'text-success' : 'text-accent-text')}>
      <Icon className="size-3.5" aria-hidden="true" />
      {up ? '+' : '−'}
      {Math.abs(kpi.delta)}
      <span className="font-normal text-muted-foreground"> vs. mes anterior</span>
    </span>
  )
}

/** Indicadores principales: una cifra grande por tarjeta, con su variación en texto + icono. */
export function KpiCards() {
  return (
    <ul className="grid grid-cols-1 gap-4 sm:grid-cols-2 xl:grid-cols-4">
      {kpis.map((k, i) => (
        <li key={k.id}>
          <Card
            variant={i === 0 ? 'inverse' : 'default'}
            className="relative flex h-full flex-col overflow-hidden p-5"
          >
            <p className={cn('text-sm font-medium', i === 0 ? 'text-on-inverse-muted' : 'text-muted-foreground')}>
              {k.label}
            </p>
            <p
              className={cn(
                'mt-3 font-display text-[2.5rem] leading-none font-extrabold tracking-[-0.04em] tabular',
                i === 0 ? 'text-accent' : 'text-foreground',
              )}
            >
              {k.value}
            </p>
            <div className="mt-auto pt-4 text-[0.8125rem]">
              {i === 0 ? (
                <span className="text-on-inverse-muted">{k.hint}</span>
              ) : (
                <div className="flex flex-col gap-0.5">
                  <Delta kpi={k} />
                  <span className="text-muted-foreground">{k.hint}</span>
                </div>
              )}
            </div>
          </Card>
        </li>
      ))}
    </ul>
  )
}
