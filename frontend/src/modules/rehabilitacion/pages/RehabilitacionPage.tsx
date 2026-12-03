import { useEffect, useState, type FormEvent } from 'react'
import { Plus, Search } from 'lucide-react'
import { PageHeader } from '@/components/shared/page-header'
import { SampleDataBadge } from '@/components/shared/sample-data-badge'
import { Badge } from '@/components/ui/badge'
import { Button } from '@/components/ui/button'
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card'
import { DataTable, type DataTableColumn } from '@/components/ui/data-table'
import { Field } from '@/components/ui/field'
import { Input } from '@/components/ui/input'
import { Modal } from '@/components/ui/modal'
import { Textarea } from '@/components/ui/textarea'
import { Tabs, TabsContent, TabsList, TabsTrigger } from '@/components/ui/tabs'
import { toast } from '@/hooks/use-toast'
import { rehabilitacionService } from '../services/rehabilitacion.service'
import type {
  EstadoRehabilitacion,
  DestinoFinal,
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
  const [procesos, setProcesos] = useState<ProcesoRehabilitacion[]>([])
  const [destinos, setDestinos] = useState<DestinoFinal[]>([])
  const [cargando, setCargando] = useState(true)
  const [error, setError] = useState<string | null>(null)
  const [busqueda, setBusqueda] = useState('')
  const [dialogo, setDialogo] = useState<'proceso' | 'destino' | null>(null)
  const [guardando, setGuardando] = useState(false)
  const [errorFormulario, setErrorFormulario] = useState<string | null>(null)

  useEffect(() => {
    let activo = true

    Promise.all([
      rehabilitacionService.listarProcesos({ pagina: 1, busqueda }),
      rehabilitacionService.listarDestinos({ pagina: 1 }),
    ])
      .then(([procesosRespuesta, destinosRespuesta]) => {
        if (!activo) return
        setProcesos(procesosRespuesta.items)
        setDestinos(destinosRespuesta.items)
        setError(null)
      })
      .catch((ex: unknown) => {
        if (!activo) return
        setError(ex instanceof Error ? ex.message : 'No se pudo cargar la rehabilitación.')
      })
      .finally(() => {
        if (activo) setCargando(false)
      })

    return () => {
      activo = false
    }
  }, [busqueda])

  async function crearProceso(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    setGuardando(true)
    setErrorFormulario(null)
    const formData = new FormData(event.currentTarget)

    try {
      const creado = await rehabilitacionService.crearProceso({
        idAnimal: Number(formData.get('idAnimal')),
        nombreAnimal: String(formData.get('nombreAnimal')).trim(),
        especie: String(formData.get('especie')).trim(),
        estado: String(formData.get('estado')) as EstadoRehabilitacion,
        estadoProceso: 'Activo',
        fechaIngreso: String(formData.get('fechaIngreso')),
        responsable: String(formData.get('responsable')).trim(),
        progreso: Number(formData.get('progreso')),
        proximaRevision: String(formData.get('proximaRevision')),
        observacion: String(formData.get('observacion')).trim(),
      })
      setProcesos((actuales) => [
        creado,
        ...actuales.filter((proceso) => proceso.idProceso !== creado.idProceso),
      ])
      setDialogo(null)
      toast({ title: 'Proceso registrado', tone: 'success' })
    } catch (ex: unknown) {
      const mensaje = ex instanceof Error ? ex.message : 'No se pudo registrar el proceso.'
      setErrorFormulario(mensaje)
      toast({ title: 'No se pudo registrar', description: mensaje, tone: 'danger' })
    } finally {
      setGuardando(false)
    }
  }

  async function crearDestino(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    setGuardando(true)
    setErrorFormulario(null)
    const formData = new FormData(event.currentTarget)

    try {
      const creado = await rehabilitacionService.crearDestino({
        idAnimal: Number(formData.get('idAnimal')),
        nombreAnimal: String(formData.get('nombreAnimal')).trim(),
        tipo: String(formData.get('tipo')) as TipoDestino,
        fecha: String(formData.get('fecha')),
        destino: String(formData.get('destino')).trim(),
        responsable: String(formData.get('responsable')).trim(),
        observacion: String(formData.get('observacion')).trim(),
      })
      setDestinos((actuales) => [
        creado,
        ...actuales.filter((destino) => destino.idDestino !== creado.idDestino),
      ])
      setDialogo(null)
      toast({ title: 'Destino final registrado', tone: 'success' })
    } catch (ex: unknown) {
      const mensaje = ex instanceof Error ? ex.message : 'No se pudo registrar el destino.'
      setErrorFormulario(mensaje)
      toast({ title: 'No se pudo registrar', description: mensaje, tone: 'danger' })
    } finally {
      setGuardando(false)
    }
  }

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
          <Button onClick={() => { setErrorFormulario(null); setDialogo('proceso') }}>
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
                  onChange={(event) => {
                    setCargando(true)
                    setBusqueda(event.target.value)
                  }}
                  placeholder="Buscar animal o responsable"
                  aria-label="Buscar proceso de rehabilitación"
                />
              </div>
              <Button variant="outline" onClick={() => { setErrorFormulario(null); setDialogo('destino') }}>
                <Plus aria-hidden="true" /> Registrar destino
              </Button>
            </CardHeader>
            <CardContent>
              {error && (
                <p className="mb-4 rounded-md border border-danger/30 bg-danger-soft p-3 text-sm text-danger" role="alert">
                  {error}
                </p>
              )}
              <DataTable
                caption="Procesos de rehabilitación"
                data={procesos}
                columns={columnas}
                getRowId={(proceso) => proceso.idProceso}
                pageSize={10}
                loading={cargando}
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
              {error && (
                <p className="mb-4 rounded-md border border-danger/30 bg-danger-soft p-3 text-sm text-danger" role="alert">
                  {error}
                </p>
              )}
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
                loading={cargando}
              />
            </CardContent>
          </Card>
        </TabsContent>
      </Tabs>

      <Modal
        open={dialogo === 'proceso'}
        onOpenChange={(open) => { if (!open) setDialogo(null) }}
        title="Registrar proceso de rehabilitación"
        description="Ingresa la información inicial del animal y su seguimiento."
        size="lg"
        footer={
          <>
            <Button type="button" variant="outline" onClick={() => setDialogo(null)}>Cancelar</Button>
            <Button type="submit" form="form-proceso-rehabilitacion" loading={guardando}>Guardar proceso</Button>
          </>
        }
      >
        <form id="form-proceso-rehabilitacion" onSubmit={crearProceso} className="grid max-h-[calc(100dvh-16rem)] gap-4 overflow-y-auto pr-2 sm:grid-cols-2">
          {errorFormulario && <p className="sm:col-span-2 text-sm text-danger" role="alert">{errorFormulario}</p>}
          <Field label="ID del animal" required><Input name="idAnimal" type="number" min="1" required /></Field>
          <Field label="Nombre del animal" required><Input name="nombreAnimal" minLength={2} required /></Field>
          <Field label="Especie" required><Input name="especie" minLength={2} required /></Field>
          <Field label="Etapa">
            <select name="estado" defaultValue="En evaluación" className="h-10 w-full rounded-md border border-input bg-surface px-3 text-sm">
              <option>En evaluación</option>
              <option>En rehabilitación</option>
              <option>Preparación para liberación</option>
              <option>En observación</option>
            </select>
          </Field>
          <Field label="Fecha de ingreso" required><Input name="fechaIngreso" type="date" required /></Field>
          <Field label="Próxima revisión" required><Input name="proximaRevision" type="date" required /></Field>
          <Field label="Responsable" required><Input name="responsable" minLength={2} required /></Field>
          <Field label="Progreso (%)" required><Input name="progreso" type="number" min="0" max="100" defaultValue="0" required /></Field>
          <Field label="Observaciones" className="sm:col-span-2"><Textarea name="observacion" rows={3} /></Field>
        </form>
      </Modal>

      <Modal
        open={dialogo === 'destino'}
        onOpenChange={(open) => { if (!open) setDialogo(null) }}
        title="Registrar destino final"
        description="Registra una liberación, traslado o ingreso a cuidado permanente."
        size="lg"
        footer={
          <>
            <Button type="button" variant="outline" onClick={() => setDialogo(null)}>Cancelar</Button>
            <Button type="submit" form="form-destino-final" loading={guardando}>Guardar destino</Button>
          </>
        }
      >
        <form id="form-destino-final" onSubmit={crearDestino} className="grid max-h-[calc(100dvh-16rem)] gap-4 overflow-y-auto pr-2 sm:grid-cols-2">
          {errorFormulario && <p className="sm:col-span-2 text-sm text-danger" role="alert">{errorFormulario}</p>}
          <Field label="ID del animal" required><Input name="idAnimal" type="number" min="1" required /></Field>
          <Field label="Nombre del animal" required><Input name="nombreAnimal" minLength={2} required /></Field>
          <Field label="Tipo de destino">
            <select name="tipo" defaultValue="Liberación" className="h-10 w-full rounded-md border border-input bg-surface px-3 text-sm">
              <option>Liberación</option>
              <option>Traslado</option>
              <option>Cuidado permanente</option>
            </select>
          </Field>
          <Field label="Fecha" required><Input name="fecha" type="date" required /></Field>
          <Field label="Destino o zona general" required hint="No ingreses coordenadas ni ubicaciones exactas de animales vulnerables." className="sm:col-span-2">
            <Input name="destino" minLength={2} required />
          </Field>
          <Field label="Responsable" required><Input name="responsable" minLength={2} required /></Field>
          <Field label="Observaciones" className="sm:col-span-2"><Textarea name="observacion" rows={3} /></Field>
        </form>
      </Modal>
    </>
  )
}
