import { useMemo, useState } from 'react'
import { Plus, Search } from 'lucide-react'
import { PageHeader } from '@/components/shared/page-header'
import { SampleDataBadge } from '@/components/shared/sample-data-badge'
import { Badge } from '@/components/ui/badge'
import { Button } from '@/components/ui/button'
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card'
import { DataTable, type DataTableColumn } from '@/components/ui/data-table'
import { Input } from '@/components/ui/input'
import { Tabs, TabsContent, TabsList, TabsTrigger } from '@/components/ui/tabs'
import { toast } from '@/hooks/use-toast'
import { rehabilitacionService } from '../services/rehabilitacion.service'
import type {
  EstadoRehabilitacion,
  ProcesoRehabilitacion,
  TipoDestino,
} from '../types/rehabilitacion.types'

const estadoTone: Record<EstadoRehabilitacion, 'warning' | 'info' | 'leaf' | 'neutral'> = {
  'En evaluación': 'warning',
  'En rehabilitación': 'info',
  'Preparación para liberación': 'leaf',
  'En observación': 'neutral',
}

const destinoTone: Record<TipoDestino, 'leaf' | 'info' | 'sand'> = {
  Liberación: 'leaf',
  Traslado: 'info',
  'Cuidado permanente': 'sand',
}

export default function RehabilitacionPage() {
  const procesos = rehabilitacionService.listarProcesosDemo()
  const destinos = rehabilitacionService.listarDestinosDemo()
  const [busqueda, setBusqueda] = useState('')

  const filtrados = useMemo(() => {
    const termino = busqueda.trim().toLocaleLowerCase()
    if (!termino) return procesos
    return procesos.filter((proceso) =>
      `${proceso.nombreAnimal} ${proceso.especie} ${proceso.responsable}`
        .toLocaleLowerCase()
        .includes(termino),
    )
  }, [busqueda, procesos])

  const columnas: DataTableColumn<ProcesoRehabilitacion>[] = [
    {
      id: 'animal',
      header: 'Animal',
      sortValue: (proceso) => proceso.nombreAnimal,
      cell: (proceso) => (
        <span className="flex flex-col">
          <span className="font-medium">{proceso.nombreAnimal}</span>
          <span className="text-xs text-muted-foreground">{proceso.especie}</span>
        </span>
      ),
    },
    {
      id: 'estado',
      header: 'Etapa',
      sortValue: (proceso) => proceso.estado,
      cell: (proceso) => (
        <Badge tone={estadoTone[proceso.estado]} dot size="sm">
          {proceso.estado}
        </Badge>
      ),
    },
    {
      id: 'progreso',
      header: 'Progreso',
      sortValue: (proceso) => proceso.progreso,
      cell: (proceso) => (
        <span className="flex items-center gap-2">
          <span className="h-2 w-16 overflow-hidden rounded-full bg-surface-sunken">
            <span className="block h-full rounded-full bg-primary" style={{ width: `${proceso.progreso}%` }} />
          </span>
          <span className="tabular text-xs text-muted-foreground">{proceso.progreso}%</span>
        </span>
      ),
    },
    {
      id: 'responsable',
      header: 'Responsable',
      sortValue: (proceso) => proceso.responsable,
      cell: (proceso) => proceso.responsable,
      hideOnMobile: true,
    },
    {
      id: 'revision',
      header: 'Próxima revisión',
      sortValue: (proceso) => proceso.proximaRevision,
      cell: (proceso) =>
        new Intl.DateTimeFormat('es-BO', { day: '2-digit', month: 'short', year: 'numeric' }).format(
          new Date(`${proceso.proximaRevision}T00:00:00`),
        ),
    },
  ]

  return (
    <>
      <PageHeader
        title="Rehabilitación"
        description="Seguimiento de animales hasta su liberación, traslado o cuidado permanente."
        meta={<SampleDataBadge />}
        actions={
          <Button
            onClick={() =>
              toast({
                title: 'Registro listo para conectar',
                description: 'Se conectará al endpoint de procesos de rehabilitación.',
                tone: 'info',
              })
            }
          >
            <Plus aria-hidden="true" /> Registrar proceso
          </Button>
        }
      />

      <section className="mb-6 grid gap-4 sm:grid-cols-3">
        <Card>
          <CardHeader><CardTitle>En rehabilitación</CardTitle></CardHeader>
          <CardContent><p className="font-display text-3xl font-bold">{procesos.filter((p) => p.estadoProceso === 'Activo').length}</p></CardContent>
        </Card>
        <Card>
          <CardHeader><CardTitle>Preparados</CardTitle></CardHeader>
          <CardContent><p className="font-display text-3xl font-bold">{procesos.filter((p) => p.estado === 'Preparación para liberación').length}</p></CardContent>
        </Card>
        <Card>
          <CardHeader><CardTitle>Destinos registrados</CardTitle></CardHeader>
          <CardContent><p className="font-display text-3xl font-bold">{destinos.length}</p></CardContent>
        </Card>
      </section>

      <Tabs defaultValue="procesos">
        <TabsList>
          <TabsTrigger value="procesos">Procesos activos</TabsTrigger>
          <TabsTrigger value="destinos">Destinos finales</TabsTrigger>
        </TabsList>

        <TabsContent value="procesos">
          <Card>
            <CardHeader>
              <div>
                <CardTitle>Seguimiento de rehabilitación</CardTitle>
                <CardDescription>Estado actual y próximas revisiones.</CardDescription>
              </div>
              <div className="relative w-full max-w-xs">
                <Search className="absolute left-3 top-1/2 size-4 -translate-y-1/2 text-muted-foreground" aria-hidden="true" />
                <Input
                  className="pl-9"
                  value={busqueda}
                  onChange={(event) => setBusqueda(event.target.value)}
                  placeholder="Buscar animal o responsable"
                  aria-label="Buscar proceso de rehabilitación"
                />
              </div>
            </CardHeader>
            <CardContent>
              <DataTable
                caption="Procesos de rehabilitación"
                data={filtrados}
                columns={columnas}
                getRowId={(proceso) => proceso.idProceso}
                pageSize={10}
                emptyTitle="No se encontraron procesos"
                emptyDescription="Prueba con otro animal, especie o responsable."
              />
            </CardContent>
          </Card>
        </TabsContent>

        <TabsContent value="destinos">
          <Card>
            <CardHeader>
              <div>
                <CardTitle>Destino final</CardTitle>
                <CardDescription>Historial de liberaciones y traslados.</CardDescription>
              </div>
            </CardHeader>
            <CardContent>
              <DataTable
                caption="Destinos finales registrados"
                data={destinos}
                columns={[
                  {
                    id: 'animal',
                    header: 'Animal',
                    sortValue: (destino) => destino.nombreAnimal,
                    cell: (destino) => destino.nombreAnimal,
                  },
                  {
                    id: 'tipo',
                    header: 'Tipo',
                    sortValue: (destino) => destino.tipo,
                    cell: (destino) => <Badge tone={destinoTone[destino.tipo]} dot size="sm">{destino.tipo}</Badge>,
                  },
                  {
                    id: 'destino',
                    header: 'Destino',
                    cell: (destino) => destino.destino,
                  },
                  {
                    id: 'fecha',
                    header: 'Fecha',
                    sortValue: (destino) => destino.fecha,
                    cell: (destino) => destino.fecha,
                  },
                  {
                    id: 'responsable',
                    header: 'Responsable',
                    cell: (destino) => destino.responsable,
                    hideOnMobile: true,
                  },
                ]}
                getRowId={(destino) => destino.idDestino}
              />
            </CardContent>
          </Card>
        </TabsContent>
      </Tabs>
    </>
  )
}
