import { useState, type ReactNode } from 'react'
import { Download, Plus, Trash2, Pencil, Eye } from 'lucide-react'
import { PageHeader } from '@/components/shared/page-header'
import { FootprintTrail } from '@/components/shared/footprint-trail'
import { SampleDataBadge } from '@/components/shared/sample-data-badge'
import { Avatar } from '@/components/ui/avatar'
import { Badge } from '@/components/ui/badge'
import { Button } from '@/components/ui/button'
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card'
import { Checkbox } from '@/components/ui/checkbox'
import { ConfirmDialog } from '@/components/ui/confirm-dialog'
import { DataTable, type DataTableColumn } from '@/components/ui/data-table'
import {
  DropdownMenu,
  DropdownMenuContent,
  DropdownMenuItem,
  DropdownMenuSeparator,
  DropdownMenuTrigger,
} from '@/components/ui/dropdown-menu'
import { EmptyState } from '@/components/ui/empty-state'
import { Field } from '@/components/ui/field'
import { Input } from '@/components/ui/input'
import { Label } from '@/components/ui/label'
import { LoadingState } from '@/components/ui/loading-state'
import { Modal } from '@/components/ui/modal'
import { Notification } from '@/components/ui/notification'
import { SearchBar } from '@/components/ui/search-bar'
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from '@/components/ui/select'
import { Skeleton } from '@/components/ui/skeleton'
import { Tabs, TabsContent, TabsList, TabsTrigger } from '@/components/ui/tabs'
import { Textarea } from '@/components/ui/textarea'
import { Tooltip } from '@/components/ui/tooltip'
import { toast } from '@/hooks/use-toast'

/* Datos de ejemplo para la tabla de demostración. */
interface Especie {
  id: number
  nombre: string
  cientifico: string
  estado: 'Vulnerable' | 'En peligro' | 'Casi amenazada'
  ingresos: number
}
const especies: Especie[] = [
  { id: 1, nombre: 'Jaguar', cientifico: 'Panthera onca', estado: 'Casi amenazada', ingresos: 3 },
  { id: 2, nombre: 'Paraba frente roja', cientifico: 'Ara rubrogenys', estado: 'En peligro', ingresos: 7 },
  { id: 3, nombre: 'Tapir amazónico', cientifico: 'Tapirus terrestris', estado: 'Vulnerable', ingresos: 2 },
  { id: 4, nombre: 'Oso bandera', cientifico: 'Myrmecophaga tridactyla', estado: 'Vulnerable', ingresos: 4 },
  { id: 5, nombre: 'Londra', cientifico: 'Pteronura brasiliensis', estado: 'En peligro', ingresos: 1 },
  { id: 6, nombre: 'Tortuga de río', cientifico: 'Podocnemis unifilis', estado: 'Vulnerable', ingresos: 12 },
]
const estadoTone = { Vulnerable: 'warning', 'En peligro': 'danger', 'Casi amenazada': 'sand' } as const

const columns: DataTableColumn<Especie>[] = [
  {
    id: 'nombre',
    header: 'Especie',
    sortValue: (r) => r.nombre,
    cell: (r) => (
      <span className="flex flex-col">
        <span className="font-medium">{r.nombre}</span>
        <span className="text-xs text-muted-foreground italic">{r.cientifico}</span>
      </span>
    ),
  },
  {
    id: 'estado',
    header: 'Estado de conservación',
    sortValue: (r) => r.estado,
    cell: (r) => <Badge tone={estadoTone[r.estado]} dot>{r.estado}</Badge>,
  },
  {
    id: 'ingresos',
    header: 'Ingresos',
    align: 'right',
    sortValue: (r) => r.ingresos,
    cell: (r) => <span className="tabular">{r.ingresos}</span>,
  },
]

function Section({ title, description, children }: { title: string; description?: string; children: ReactNode }) {
  return (
    <section className="grid grid-cols-1 gap-5 border-t border-border py-10 lg:grid-cols-[16rem_minmax(0,1fr)] lg:gap-10">
      <div>
        <h2 className="font-display text-lg font-bold">{title}</h2>
        {description && <p className="mt-1 text-sm text-muted-foreground">{description}</p>}
      </div>
      <div className="min-w-0">{children}</div>
    </section>
  )
}

export default function ComponentsGuidePage() {
  const [search, setSearch] = useState('')
  const [modalOpen, setModalOpen] = useState(false)
  const [confirmOpen, setConfirmOpen] = useState(false)
  const [loadingTable, setLoadingTable] = useState(false)

  return (
    <>
      <PageHeader
        title="Guía de componentes"
        description="Catálogo vivo del design system de RASTRO. Antes de crear un componente nuevo, revisa si ya existe aquí."
        meta={<SampleDataBadge />}
      />

      <Section title="Botones" description="Una acción principal por vista. El texto dice exactamente qué ocurre.">
        <div className="flex flex-wrap items-center gap-3">
          <Button>
            <Plus aria-hidden="true" /> Registrar ingreso
          </Button>
          <Button variant="secondary">Guardar borrador</Button>
          <Button variant="outline">Ver historial</Button>
          <Button variant="ghost">Cancelar</Button>
          <Button variant="accent">Apoyar campaña</Button>
          <Button variant="danger">
            <Trash2 aria-hidden="true" /> Eliminar
          </Button>
          <Button variant="link">Ver más detalles</Button>
        </div>
        <div className="mt-4 flex flex-wrap items-center gap-3">
          <Button size="sm">Pequeño</Button>
          <Button size="lg">Grande</Button>
          <Button loading>Guardando</Button>
          <Button disabled>Deshabilitado</Button>
          <Tooltip content="Descargar informe">
            <Button size="icon" variant="outline" aria-label="Descargar informe">
              <Download aria-hidden="true" />
            </Button>
          </Tooltip>
        </div>
      </Section>

      <Section title="Etiquetas y avatares" description="Las etiquetas tienen forma de hoja: es una firma visual de la marca.">
        <div className="flex flex-wrap items-center gap-2">
          <Badge>Neutral</Badge>
          <Badge tone="forest">Aliada</Badge>
          <Badge tone="leaf" dot>En recuperación</Badge>
          <Badge tone="sand">Campaña</Badge>
          <Badge tone="info" dot>En revisión</Badge>
          <Badge tone="warning" dot>Pendiente</Badge>
          <Badge tone="danger" dot>Crítico</Badge>
          <Badge tone="outline">Borrador</Badge>
        </div>
        <div className="mt-5 flex items-center gap-3">
          <Avatar name="Lucía Vaca" size="sm" />
          <Avatar name="Marco Suárez" />
          <Avatar name="Ana Justiniano" size="lg" />
        </div>
      </Section>

      <Section title="Formularios" description="Field enlaza etiqueta, ayuda y error para lectores de pantalla.">
        <div className="grid max-w-2xl gap-5 sm:grid-cols-2">
          <Field label="Nombre común" required hint="Como lo conoce la gente de la zona.">
            <Input placeholder="Ej.: Paraba frente roja" />
          </Field>
          <Field label="Correo de contacto" error="Escribe un correo válido, por ejemplo nombre@dominio.org.">
            <Input type="email" defaultValue="refugio@" />
          </Field>
          <Field label="Prioridad">
            {(control) => (
              <Select defaultValue="media">
                <SelectTrigger {...control}>
                  <SelectValue placeholder="Elige una prioridad" />
                </SelectTrigger>
                <SelectContent>
                  <SelectItem value="alta">Alta</SelectItem>
                  <SelectItem value="media">Media</SelectItem>
                  <SelectItem value="baja">Baja</SelectItem>
                </SelectContent>
              </Select>
            )}
          </Field>
          <div className="flex flex-col gap-1.5">
            <span className="text-sm font-medium">Búsqueda</span>
            <SearchBar value={search} onChange={setSearch} placeholder="Buscar especie…" />
          </div>
          <Field label="Descripción del rescate" className="sm:col-span-2">
            <Textarea placeholder="Qué pasó, dónde (zona general) y en qué estado estaba el animal." />
          </Field>
          <div className="flex items-center gap-2.5 sm:col-span-2">
            <Checkbox id="guia-check" defaultChecked />
            <Label htmlFor="guia-check">Ocultar ubicación exacta en el sitio público</Label>
          </div>
        </div>
      </Section>

      <Section title="Tarjetas" description="Variantes por jerarquía: estándar, hundida, inversa (máx. una por vista).">
        <div className="grid gap-4 md:grid-cols-3">
          <Card>
            <CardHeader>
              <div>
                <CardTitle>Estándar</CardTitle>
                <CardDescription>Para la mayoría de paneles.</CardDescription>
              </div>
            </CardHeader>
            <CardContent className="text-sm">Contenido de la tarjeta.</CardContent>
          </Card>
          <Card variant="sunken" className="p-6">
            <p className="font-display font-bold">Hundida</p>
            <p className="mt-1 text-sm text-muted-foreground">Agrupa sin competir.</p>
          </Card>
          <Card variant="inverse" className="p-6">
            <p className="font-display font-bold">Inversa</p>
            <p className="mt-1 text-sm text-on-inverse-muted">Un énfasis por vista.</p>
          </Card>
        </div>
      </Section>

      <Section title="Tabla de datos" description="Ordenable y paginada. En móvil se convierte en tarjetas.">
        <div className="mb-3 flex justify-end">
          <Button size="sm" variant="outline" onClick={() => setLoadingTable((v) => !v)}>
            {loadingTable ? 'Mostrar datos' : 'Simular carga'}
          </Button>
        </div>
        <DataTable
          caption="Especies de ejemplo"
          data={especies}
          columns={columns}
          getRowId={(r) => r.id}
          pageSize={4}
          loading={loadingTable}
        />
      </Section>

      <Section title="Pestañas y menús">
        <div className="flex flex-col gap-6">
          <Tabs defaultValue="general">
            <TabsList>
              <TabsTrigger value="general">General</TabsTrigger>
              <TabsTrigger value="medico">Historial médico</TabsTrigger>
              <TabsTrigger value="alimentacion">Alimentación</TabsTrigger>
            </TabsList>
            <TabsContent value="general" className="text-sm text-muted-foreground">
              Datos generales del animal.
            </TabsContent>
            <TabsContent value="medico" className="text-sm text-muted-foreground">
              Información privada: solo personal veterinario.
            </TabsContent>
            <TabsContent value="alimentacion" className="text-sm text-muted-foreground">
              Dieta y horarios.
            </TabsContent>
          </Tabs>
          <div>
            <DropdownMenu>
              <DropdownMenuTrigger asChild>
                <Button variant="outline">Acciones del registro</Button>
              </DropdownMenuTrigger>
              <DropdownMenuContent align="start">
                <DropdownMenuItem onSelect={() => toast({ title: 'Vista de detalle', description: 'Ejemplo de acción desde un menú.' })}>
                  <Eye aria-hidden="true" /> Ver detalle
                </DropdownMenuItem>
                <DropdownMenuItem onSelect={() => setModalOpen(true)}>
                  <Pencil aria-hidden="true" /> Editar
                </DropdownMenuItem>
                <DropdownMenuSeparator />
                <DropdownMenuItem tone="danger" onSelect={() => setConfirmOpen(true)}>
                  <Trash2 aria-hidden="true" /> Eliminar
                </DropdownMenuItem>
              </DropdownMenuContent>
            </DropdownMenu>
          </div>
        </div>
      </Section>

      <Section title="Diálogos y notificaciones">
        <div className="flex flex-wrap gap-3">
          <Button variant="outline" onClick={() => setModalOpen(true)}>Abrir modal</Button>
          <Button variant="outline" onClick={() => setConfirmOpen(true)}>Abrir confirmación</Button>
          <Button variant="outline" onClick={() => toast({ title: 'Campaña publicada', description: 'Ya es visible en el sitio público.', tone: 'success' })}>
            Mostrar toast
          </Button>
        </div>
        <div className="mt-5 grid gap-3">
          <Notification tone="info" title="La organización está en revisión">
            Un administrador de la plataforma revisará los datos antes de aprobarla como aliada.
          </Notification>
          <Notification tone="warning" title="Hay 2 reportes sin revisar desde hace más de 24 h" />
          <Notification tone="danger" title="No se pudo guardar el registro">
            Revisa tu conexión e inténtalo de nuevo. Los cambios siguen en el formulario.
          </Notification>
        </div>
        <Modal
          open={modalOpen}
          onOpenChange={setModalOpen}
          title="Editar necesidad"
          description="Los cambios se verán en el perfil público de la organización."
          footer={
            <>
              <Button variant="ghost" onClick={() => setModalOpen(false)}>Cancelar</Button>
              <Button onClick={() => { setModalOpen(false); toast({ title: 'Necesidad actualizada', tone: 'success' }) }}>
                Guardar cambios
              </Button>
            </>
          }
        >
          <Field label="Descripción">
            <Input defaultValue="Frutas para aves rescatadas" />
          </Field>
        </Modal>
        <ConfirmDialog
          open={confirmOpen}
          onOpenChange={setConfirmOpen}
          tone="danger"
          title="¿Eliminar este registro?"
          description="Se borrará de forma permanente. Esta acción no se puede deshacer."
          confirmLabel="Eliminar registro"
          onConfirm={() => { setConfirmOpen(false); toast({ title: 'Registro eliminado', tone: 'danger' }) }}
        />
      </Section>

      <Section title="Estados" description="Vacío, cargando y esqueletos.">
        <div className="grid gap-4 md:grid-cols-3">
          <Card>
            <EmptyState title="Sin campañas activas" description="Crea una campaña para que aparezca en el sitio público." />
          </Card>
          <Card>
            <LoadingState />
          </Card>
          <Card className="flex flex-col gap-3 p-6">
            <Skeleton className="h-32 w-full rounded-md" />
            <Skeleton className="h-4 w-2/3" />
            <Skeleton className="h-3 w-1/2" />
          </Card>
        </div>
      </Section>

      <Section title="Sendero de huellas" description="Elemento firma. Úsalo con moderación: separadores y momentos especiales.">
        <div className="relative h-32 overflow-hidden rounded-lg bg-surface-sunken text-leaf">
          <FootprintTrail className="absolute inset-4" steps={14} />
        </div>
      </Section>
    </>
  )
}
