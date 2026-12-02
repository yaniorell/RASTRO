import { useState } from 'react'
import { BarChart3, Table2 } from 'lucide-react'
import {
  Bar,
  BarChart,
  CartesianGrid,
  ResponsiveContainer,
  Tooltip,
  XAxis,
  YAxis,
  type TooltipContentProps,
  type TooltipValueType,
} from 'recharts'
import { Button } from '@/components/ui/button'
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card'
import { activity } from './demo-data'

/* Orden fijo de series (no se reasigna al filtrar): chart-1, chart-2. */
const SERIES = [
  { key: 'ingresos', label: 'Ingresos', color: 'var(--chart-1)' },
  { key: 'liberaciones', label: 'Liberaciones', color: 'var(--chart-2)' },
] as const

function ChartTooltip({ active, payload, label }: TooltipContentProps<TooltipValueType, string | number>) {
  if (!active || !payload?.length) return null
  return (
    <div className="rounded-md border border-border bg-surface px-3 py-2.5 text-sm shadow-md">
      <p className="font-display font-bold">{label}</p>
      <ul className="mt-1.5 space-y-1">
        {payload.map((p) => {
          const s = SERIES.find((x) => x.key === p.dataKey)
          return (
            <li key={String(p.dataKey)} className="flex items-center gap-2">
              <span className="size-2.5 rounded-xs" style={{ background: s?.color }} aria-hidden="true" />
              <span className="text-muted-foreground">{s?.label}</span>
              <span className="ml-auto pl-4 font-medium tabular">{p.value}</span>
            </li>
          )
        })}
      </ul>
    </div>
  )
}

function Legend() {
  return (
    <ul className="flex items-center gap-4 text-sm" aria-label="Leyenda">
      {SERIES.map((s) => (
        <li key={s.key} className="flex items-center gap-2">
          <span className="size-2.5 rounded-xs" style={{ background: s.color }} aria-hidden="true" />
          {s.label}
        </li>
      ))}
    </ul>
  )
}

/** Ingresos vs. liberaciones por mes. Un solo eje (ambas son conteos de animales). */
export function ActivityChart() {
  const [asTable, setAsTable] = useState(false)
  const total = activity.reduce(
    (acc, m) => ({ ingresos: acc.ingresos + m.ingresos, liberaciones: acc.liberaciones + m.liberaciones }),
    { ingresos: 0, liberaciones: 0 },
  )

  return (
    <Card className="h-full">
      <CardHeader>
        <div>
          <CardTitle>Ingresos y liberaciones</CardTitle>
          <CardDescription>
            Últimos 6 meses: {total.ingresos} ingresos y {total.liberaciones} liberaciones.
          </CardDescription>
        </div>
        <Button
          variant="ghost"
          size="sm"
          onClick={() => setAsTable((v) => !v)}
          aria-pressed={asTable}
        >
          {asTable ? <BarChart3 aria-hidden="true" /> : <Table2 aria-hidden="true" />}
          {asTable ? 'Ver gráfico' : 'Ver tabla'}
        </Button>
      </CardHeader>
      <CardContent>
        {asTable ? (
          <table className="w-full text-sm">
            <caption className="sr-only">Ingresos y liberaciones por mes (datos de ejemplo)</caption>
            <thead>
              <tr className="border-b border-border text-muted-foreground">
                <th scope="col" className="py-2 text-left font-medium">Mes</th>
                {SERIES.map((s) => (
                  <th key={s.key} scope="col" className="py-2 text-right font-medium">{s.label}</th>
                ))}
              </tr>
            </thead>
            <tbody>
              {activity.map((m) => (
                <tr key={m.mes} className="border-b border-border last:border-0">
                  <th scope="row" className="py-2 text-left font-medium">{m.mes}</th>
                  <td className="py-2 text-right tabular">{m.ingresos}</td>
                  <td className="py-2 text-right tabular">{m.liberaciones}</td>
                </tr>
              ))}
            </tbody>
          </table>
        ) : (
          <>
            <Legend />
            <div
              className="mt-4 h-72 xl:h-80"
              role="img"
              aria-label={`Gráfico de barras de ingresos y liberaciones por mes. Total: ${total.ingresos} ingresos y ${total.liberaciones} liberaciones. Usa "Ver tabla" para leer los valores.`}
            >
              <ResponsiveContainer width="100%" height="100%">
                <BarChart data={activity} barGap={2} barCategoryGap="28%" margin={{ top: 4, right: 4, bottom: 0, left: -20 }}>
                  <CartesianGrid vertical={false} stroke="var(--chart-grid)" strokeDasharray="0" />
                  <XAxis
                    dataKey="mes"
                    tickLine={false}
                    axisLine={false}
                    tick={{ fill: 'var(--chart-axis)', fontSize: 12 }}
                    dy={6}
                  />
                  <YAxis
                    allowDecimals={false}
                    tickLine={false}
                    axisLine={false}
                    tick={{ fill: 'var(--chart-axis)', fontSize: 12 }}
                    width={44}
                  />
                  <Tooltip
                    cursor={{ fill: 'var(--muted)', opacity: 0.6 }}
                    content={(props) => <ChartTooltip {...props} />}
                  />
                  {SERIES.map((s) => (
                    <Bar
                      key={s.key}
                      dataKey={s.key}
                      name={s.label}
                      fill={s.color}
                      radius={[4, 4, 0, 0]}
                      maxBarSize={22}
                      isAnimationActive={false}
                    />
                  ))}
                </BarChart>
              </ResponsiveContainer>
            </div>
          </>
        )}
      </CardContent>
    </Card>
  )
}
