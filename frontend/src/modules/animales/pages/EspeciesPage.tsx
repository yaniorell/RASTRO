import { useCallback, useEffect, useState } from 'react'
import { Link, useOutletContext } from 'react-router-dom'
import { Ban, CheckCircle2, Pencil, Plus } from 'lucide-react'
import { PageHeader } from '@/components/shared/page-header'
import { Badge } from '@/components/ui/badge'
import { Button } from '@/components/ui/button'
import { ConfirmDialog } from '@/components/ui/confirm-dialog'
import { DataTable, type DataTableColumn } from '@/components/ui/data-table'
import { EmptyState } from '@/components/ui/empty-state'
import { Notification } from '@/components/ui/notification'
import { Pagination } from '@/components/ui/pagination'
import { SearchBar } from '@/components/ui/search-bar'
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from '@/components/ui/select'
import { toast } from '@/hooks/use-toast'
import type { UsuarioSesion } from '@/types/auth'
import { ErrorAviso } from '../components/error-aviso'
import { EspecieFormModal } from '../components/especie-form-modal'
import { useApiData } from '../hooks/use-api-data'
import { especiesService } from '../services/animales.service'
import { esNoAutorizado, mensajeDeError } from '../services/api-errors'
import type { Especie } from '../types/animales.types'

const TAMANO_PAGINA = 15
const TODAS = '__todas__'

/** Administración del catálogo global de especies (exclusivo PlatformAdmin). */
export default function EspeciesPage() {
  const { user } = useOutletContext<{ user: UsuarioSesion }>()
  const esAdminPlataforma = user.rol === 'administradorPlataforma'

  const [texto, setTexto] = useState('')
  const [busqueda, setBusqueda] = useState('')
  const [filtroEstado, setFiltroEstado] = useState<string>(TODAS)
  const [pagina, setPagina] = useState(1)

  const [sinSesionAccion, setSinSesionAccion] = useState(false)
  const marcarSinSesion = useCallback(() => setSinSesionAccion(true), [])

  const [modalCrearAbierto, setModalCrearAbierto] = useState(false)
  const [especieEnEdicion, setEspecieEnEdicion] = useState<Especie | null>(null)
  const [especiePorDesactivar, setEspeciePorDesactivar] = useState<Especie | null>(null)
  const [cambiandoEstadoId, setCambiandoEstadoId] = useState<number | null>(null)

  useEffect(() => {
    const t = setTimeout(() => {
      setBusqueda(texto.trim())
      setPagina(1)
    }, 350)
    return () => clearTimeout(t)
  }, [texto])

  const activoParam =
    filtroEstado === 'activas' ? true : filtroEstado === 'inactivas' ? false : undefined

  const listado = useApiData(
    (signal) =>
      esAdminPlataforma
        ? especiesService.listar(
            {
              search: busqueda || undefined,
              activo: activoParam,
              pagina,
              tamanoPagina: TAMANO_PAGINA,
            },
            { signal },
          )
        : Promise.resolve({ items: [], total: 0, pagina: 1, tamanoPagina: TAMANO_PAGINA }),
    [esAdminPlataforma, busqueda, activoParam, pagina],
  )

  const sinSesion = sinSesionAccion || esNoAutorizado(listado.error)

  if (!esAdminPlataforma) {
    return (
      <EmptyState
        title="Acceso exclusivo para administrador de plataforma"
        description="Solo el administrador de plataforma puede crear, editar o desactivar especies del catálogo global."
        action={
          <Button asChild variant="outline">
            <Link to="/dashboard/animales">Volver a animales</Link>
          </Button>
        }
      />
    )
  }

  async function cambiarEstado(especie: Especie, activo: boolean) {
    setCambiandoEstadoId(especie.idEspecie)
    try {
      const actualizada = await especiesService.cambiarEstado(especie.idEspecie, { activo })
      listado.setData((prev) =>
        prev
          ? {
              ...prev,
              items: prev.items.map((x) =>
                x.idEspecie === actualizada.idEspecie ? actualizada : x,
              ),
            }
          : { items: [actualizada], total: 1, pagina: 1, tamanoPagina: TAMANO_PAGINA },
      )
      toast({
        title: activo ? 'Especie activada' : 'Especie desactivada',
        tone: 'success',
      })
      if (!activo) setEspeciePorDesactivar(null)
    } catch (error) {
      if (esNoAutorizado(error)) marcarSinSesion()
      toast({
        title: 'No se pudo cambiar el estado',
        description: mensajeDeError(error),
        tone: 'danger',
      })
    } finally {
      setCambiandoEstadoId(null)
    }
  }

  const totalPaginas = listado.data
    ? Math.max(1, Math.ceil(listado.data.total / listado.data.tamanoPagina))
    : 1

  const hayFiltros = Boolean(busqueda) || filtroEstado !== TODAS

  function limpiarFiltros() {
    setTexto('')
    setBusqueda('')
    setFiltroEstado(TODAS)
    setPagina(1)
  }

  const columnas: DataTableColumn<Especie>[] = [
    {
      id: 'nombreComun',
      header: 'Nombre común',
      sortValue: (e) => e.nombreComun,
      cell: (e) => <span className="font-medium">{e.nombreComun}</span>,
    },
    {
      id: 'nombreCientifico',
      header: 'Nombre científico',
      sortValue: (e) => e.nombreCientifico ?? '',
      cell: (e) =>
        e.nombreCientifico ? (
          <span className="italic text-muted-foreground">{e.nombreCientifico}</span>
        ) : (
          <span className="text-muted-foreground">—</span>
        ),
    },
    {
      id: 'activo',
      header: 'Estado',
      sortValue: (e) => (e.activo ? 'activa' : 'inactiva'),
      cell: (e) => (
        <Badge size="sm" tone={e.activo ? 'leaf' : 'neutral'} dot>
          {e.activo ? 'Activa' : 'Inactiva'}
        </Badge>
      ),
    },
    {
      id: 'acciones',
      header: 'Acciones',
      align: 'right',
      cell: (e) => (
        <div className="flex justify-end gap-1">
          <Button
            size="icon-sm"
            variant="ghost"
            aria-label={`Editar especie ${e.nombreComun}`}
            onClick={() => setEspecieEnEdicion(e)}
          >
            <Pencil aria-hidden="true" />
          </Button>
          {e.activo ? (
            <Button
              size="icon-sm"
              variant="ghost"
              className="text-danger hover:bg-danger-soft"
              aria-label={`Desactivar especie ${e.nombreComun}`}
              disabled={cambiandoEstadoId === e.idEspecie}
              onClick={() => setEspeciePorDesactivar(e)}
            >
              <Ban aria-hidden="true" />
            </Button>
          ) : (
            <Button
              size="icon-sm"
              variant="ghost"
              className="text-primary hover:bg-accent-soft"
              aria-label={`Activar especie ${e.nombreComun}`}
              loading={cambiandoEstadoId === e.idEspecie}
              onClick={() => cambiarEstado(e, true)}
            >
              <CheckCircle2 aria-hidden="true" />
            </Button>
          )}
        </div>
      ),
    },
  ]

  return (
    <>
      <PageHeader
        title="Catálogo de especies"
        description="Catálogo global de especies silvestres disponible para todas las organizaciones."
        actions={
          <Button onClick={() => setModalCrearAbierto(true)}>
            <Plus aria-hidden="true" /> Nueva especie
          </Button>
        }
      />

      {sinSesion && (
        <Notification tone="info" title="Inicio de sesión pendiente" className="mb-6">
          Esta administración requiere una sesión con rol de administrador de plataforma y token
          JWT válido.
        </Notification>
      )}

      <div className="mb-6 grid gap-3 rounded-lg border border-border bg-surface p-4 md:grid-cols-[1fr_14rem]">
        <SearchBar
          value={texto}
          onChange={setTexto}
          label="Buscar especies"
          placeholder="Buscar por nombre común o científico…"
        />

        <Select
          value={filtroEstado}
          onValueChange={(v) => {
            setFiltroEstado(v)
            setPagina(1)
          }}
        >
          <SelectTrigger aria-label="Filtrar por estado">
            <SelectValue placeholder="Todas" />
          </SelectTrigger>
          <SelectContent>
            <SelectItem value={TODAS}>Todas</SelectItem>
            <SelectItem value="activas">Solo activas</SelectItem>
            <SelectItem value="inactivas">Solo inactivas</SelectItem>
          </SelectContent>
        </Select>
      </div>

      {listado.error ? (
        <ErrorAviso error={listado.error} que="las especies" onReintentar={listado.recargar} />
      ) : (
        <>
          {listado.data && (
            <p className="mb-3 text-[0.8125rem] text-muted-foreground tabular" aria-live="polite">
              {listado.data.total === 1 ? '1 especie' : `${listado.data.total} especies`}
              {busqueda && ` para «${busqueda}»`}
            </p>
          )}

          <DataTable
            caption="Catálogo global de especies"
            data={listado.data?.items ?? []}
            columns={columnas}
            getRowId={(e) => e.idEspecie}
            loading={listado.cargando && !listado.data}
            emptyTitle={
              hayFiltros ? 'Ninguna especie coincide con los filtros' : 'Todavía no hay especies'
            }
            emptyDescription={
              hayFiltros
                ? 'Prueba cambiando el término de búsqueda o el filtro de estado.'
                : 'Registra la primera especie del catálogo global.'
            }
            emptyAction={
              hayFiltros ? (
                <Button variant="outline" onClick={limpiarFiltros}>
                  Limpiar filtros
                </Button>
              ) : (
                <Button onClick={() => setModalCrearAbierto(true)}>
                  <Plus aria-hidden="true" /> Nueva especie
                </Button>
              )
            }
          />

          {listado.data && listado.data.total > TAMANO_PAGINA && (
            <Pagination
              page={listado.data.pagina}
              totalPages={totalPaginas}
              onPageChange={setPagina}
              className="mt-6 justify-center"
            />
          )}
        </>
      )}

      <EspecieFormModal
        open={modalCrearAbierto}
        onOpenChange={setModalCrearAbierto}
        onNoAutorizado={marcarSinSesion}
        onGuardado={() => {
          setPagina(1)
          listado.recargar()
        }}
      />

      <EspecieFormModal
        open={especieEnEdicion !== null}
        onOpenChange={(open) => !open && setEspecieEnEdicion(null)}
        especie={especieEnEdicion}
        onNoAutorizado={marcarSinSesion}
        onGuardado={(actualizada) => {
          listado.setData((prev) =>
            prev
              ? {
                  ...prev,
                  items: prev.items.map((x) =>
                    x.idEspecie === actualizada.idEspecie ? actualizada : x,
                  ),
                }
              : { items: [actualizada], total: 1, pagina: 1, tamanoPagina: TAMANO_PAGINA },
          )
        }}
      />

      <ConfirmDialog
        open={especiePorDesactivar !== null}
        onOpenChange={(open) => !open && cambiandoEstadoId === null && setEspeciePorDesactivar(null)}
        tone="danger"
        title="¿Desactivar especie?"
        description={
          especiePorDesactivar && (
            <>
              Se desactivará «{especiePorDesactivar.nombreComun}». No aparecerá como opción para
              nuevos ingresos, pero los animales ya registrados conservarán su referencia.
            </>
          )
        }
        confirmLabel="Desactivar especie"
        loading={
          especiePorDesactivar !== null && cambiandoEstadoId === especiePorDesactivar.idEspecie
        }
        onConfirm={() => {
          if (especiePorDesactivar) void cambiarEstado(especiePorDesactivar, false)
        }}
      />
    </>
  )
}
