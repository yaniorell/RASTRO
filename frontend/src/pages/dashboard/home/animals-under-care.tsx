import { Badge } from '@/components/ui/badge'
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card'
import { DataTable, type DataTableColumn } from '@/components/ui/data-table'
import { byState, recentAnimals, type AnimalState } from './demo-data'

type Animal = (typeof recentAnimals)[number]

const stateTone: Record<AnimalState, 'danger' | 'neutral' | 'info' | 'leaf'> = {
  Crítico: 'danger',
  Estable: 'neutral',
  'En rehabilitación': 'info',
  'Listo para liberación': 'leaf',
}

const columns: DataTableColumn<Animal>[] = [
  {
    id: 'nombre',
    header: 'Animal',
    sortValue: (a) => a.nombre,
    cell: (a) => (
      <span className="flex flex-col">
        <span className="font-medium">{a.nombre}</span>
        <span className="text-xs text-muted-foreground">{a.especie}</span>
      </span>
    ),
  },
  {
    id: 'estado',
    header: 'Estado',
    sortValue: (a) => a.estado,
    cell: (a) => (
      <Badge tone={stateTone[a.estado]} dot size="sm">
        {a.estado}
      </Badge>
    ),
  },
  { id: 'recinto', header: 'Recinto', cell: (a) => a.recinto },
]

/** Resumen por estado (barras de un solo tono, con etiqueta y valor) + últimos registros. */
export function AnimalsUnderCare() {
  const total = byState.reduce((s, x) => s + x.cantidad, 0)
  const max = Math.max(...byState.map((x) => x.cantidad))

  return (
    <Card className="h-full">
      <CardHeader>
        <div>
          <CardTitle>Animales bajo cuidado</CardTitle>
          <CardDescription>{total} animales según su etapa de atención.</CardDescription>
        </div>
      </CardHeader>
      <CardContent className="flex flex-col gap-6">
        <ul className="space-y-3">
          {byState.map((s) => (
            <li key={s.estado}>
              <div className="flex items-baseline justify-between text-sm">
                <span>{s.estado}</span>
                <span className="font-medium tabular">
                  {s.cantidad}
                  <span className="ml-1.5 font-normal text-muted-foreground">
                    ({Math.round((s.cantidad / total) * 100)}%)
                  </span>
                </span>
              </div>
              <div className="mt-1.5 h-2 rounded-full bg-surface-sunken" aria-hidden="true">
                <div
                  className="h-full rounded-full bg-chart-1"
                  style={{ width: `${(s.cantidad / max) * 100}%` }}
                />
              </div>
            </li>
          ))}
        </ul>
        <div>
          <p className="mb-3 text-sm font-medium">Últimos registros</p>
          <DataTable
            caption="Últimos animales registrados (datos de ejemplo)"
            data={recentAnimals}
            columns={columns}
            getRowId={(a) => a.id}
          />
        </div>
      </CardContent>
    </Card>
  )
}
