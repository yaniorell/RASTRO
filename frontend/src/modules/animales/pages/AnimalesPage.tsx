import { useCallback, useEffect, useId, useState } from 'react'
import { Link, useOutletContext } from 'react-router-dom'
import { Ban, Eye, Pencil, Plus } from 'lucide-react'
import { PageHeader } from '@/components/shared/page-header'
import { Badge } from '@/components/ui/badge'
import { Button } from '@/components/ui/button'
import { Checkbox } from '@/components/ui/checkbox'
import { DataTable, type DataTableColumn } from '@/components/ui/data-table'
import { EmptyState } from '@/components/ui/empty-state'
import { Label } from '@/components/ui/label'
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
import type { UsuarioSesion } from '@/types/auth'
import type { Rol } from '@/types/domain'
import { AnimalFormModal } from '../components/animal-form-modal'
import { AnularAnimalModal } from '../components/anular-animal-modal'
import { ErrorAviso } from '../components/error-aviso'
import {
  ESTADO_ANIMAL,
  SEXO_ANIMAL,
  etiqueta,
  formatearFecha,
  nombreVisibleAnimal,
  opciones,
} from '../components/etiquetas'
import { useApiData } from '../hooks/use-api-data'
import { animalesService, especiesService } from '../services/animales.service'
import { esNoAutorizado } from '../services/api-errors'
import type { Animal, EstadoGeneralAnimal } from '../types/animales.types'

const BASE = '/dashboard/animales'
const TAMANO_PAGINA = 12
const TODAS = '__todas__'

const ROLES_GESTION: Rol[] = [
  'administradorPlataforma',
  'administradorOrganizacion',
  'veterinario',
  'cuidador',
]
const ROLES_ANULACION: Rol[] = [
  'administradorPlataforma',
  'administradorOrganizacion',
  'veterinario',
]

/** Listado principal de animales ingresados en la organización activa. */
export default function AnimalesPage() {
  const { user: usuario } = useOutletContext<{ user: UsuarioSesion }>()
  const idOrganizacion = usuario.idOrganizacion
  const puedeGestionar = ROLES_GESTION.includes(usuario.rol)
  const puedeAnular = ROLES_ANULACION.includes(usuario.rol)

  const checkboxId = useId()
  const [texto, setTexto] = useState('')
  const [busqueda, setBusqueda] = useState('')
  const [filtroEspecie, setFiltroEspecie] = useState<string>(TODAS)
  const [filtroEstado, setFiltroEstado] = useState<string>(TODAS)
  const [incluirAnulados, setIncluirAnulados] = useState(false)
  const [pagina, setPagina] = useState(1)

  const [sinSesionAccion, setSinSesionAccion] = useState(false)
  const marcarSinSesion = useCallback(() => setSinSesionAccion(true), [])

  const [modalRegistroAbierto, setModalRegistroAbierto] = useState(false)
  const [animalEnEdicion, setAnimalEnEdicion] = useState<Animal | null>(null)
  const [animalPorAnular, setAnimalPorAnular] = useState<Animal | null>(null)

  useEffect(() => {
    const t = setTimeout(() => {
      setBusqueda(texto.trim())
      setPagina(1)
    }, 350)
    return () => clearTimeout(t)
  }, [texto])

  const idEspecie = filtroEspecie === TODAS ? undefined : Number(filtroEspecie)
  const estadoGeneral =
    filtroEstado === TODAS ? undefined : (filtroEstado as EstadoGeneralAnimal)

  const listado = useApiData(
    (signal) =>
      idOrganizacion
        ? animalesService.listar(
            idOrganizacion,
            {
              search: busqueda || undefined,
              idEspecie,
              estadoGeneral,
              incluirAnulados,
              pagina,
              tamanoPagina: TAMANO_PAGINA,
            },
            { signal },
          )
        : Promise.resolve({ items: [], total: 0, pagina: 1, tamanoPagina: TAMANO_PAGINA }),
    [idOrganizacion, busqueda, idEspecie, estadoGeneral, incluirAnulados, pagina],
  )

  const especies = useApiData(
    (signal) => especiesService.listar({ activo: true, tamanoPagina: 100 }, { signal }),
    [],
  )

  const sinSesion = sinSesionAccion || esNoAutorizado(listado.error)

  if (!idOrganizacion || !puedeGestionar) {
    return (
      <EmptyState
        title="Acceso restringido al personal de la organización"
        description="Solo los miembros autorizados de una organización pueden consultar y gestionar sus animales."
      />
    )
  }

  const totalPaginas = listado.data
    ? Math.max(1, Math.ceil(listado.data.total / listado.data.tamanoPagina))
    : 1

  const hayFiltros =
    Boolean(busqueda) ||
    filtroEspecie !== TODAS ||
    filtroEstado !== TODAS ||
    incluirAnulados

  function limpiarFiltros() {
    setTexto('')
    setBusqueda('')
    setFiltroEspecie(TODAS)
    setFiltroEstado(TODAS)
    setIncluirAnulados(false)
    setPagina(1)
  }

  const columnas: DataTableColumn<Animal>[] = [
    {
      id: 'animal',
      header: 'Animal',
      sortValue: (a) => nombreVisibleAnimal(a),
      cell: (a) => (
        <div className="flex flex-col">
          <Link
            to={`${BASE}/${a.idAnimal}`}
            className="font-medium text-foreground underline-offset-4 hover:text-primary hover:underline"
          >
            {nombreVisibleAnimal(a)}
          </Link>
          {a.codigoInterno && a.nombre && (
            <span className="text-xs text-muted-foreground tabular">{a.codigoInterno}</span>
          )}
        </div>
      ),
    },
    {
      id: 'especie',
      header: 'Especie',
      sortValue: (a) => a.nombreEspecie ?? '',
      cell: (a) =>
        a.nombreEspecie ? (
          <div className="flex flex-col">
            <span>{a.nombreEspecie}</span>
            {a.nombreCientifico && (
              <span className="text-xs italic text-muted-foreground">{a.nombreCientifico}</span>
            )}
          </div>
        ) : (
          <span className="text-muted-foreground">Sin asignar</span>
        ),
    },
    {
      id: 'sexo',
      header: 'Sexo',
      hideOnMobile: true,
      sortValue: (a) => a.sexo,
      cell: (a) => {
        const s = etiqueta(SEXO_ANIMAL, a.sexo)
        return (
          <Badge size="sm" tone={s.tone}>
            {s.label}
          </Badge>
        )
      },
    },
    {
      id: 'fechaIngreso',
      header: 'Ingreso',
      sortValue: (a) => a.fechaIngreso,
      cell: (a) => (
        <span className="text-muted-foreground tabular">{formatearFecha(a.fechaIngreso)}</span>
      ),
    },
    {
      id: 'estadoGeneral',
      header: 'Estado',
      sortValue: (a) => a.estadoGeneral,
      cell: (a) => {
        const est = etiqueta(ESTADO_ANIMAL, a.estadoGeneral)
        return (
          <div className="flex flex-wrap items-center gap-1.5">
            <Badge size="sm" tone={est.tone} dot>
              {est.label}
            </Badge>
            {a.anulado && (
              <Badge size="sm" tone="danger">
                Anulado
              </Badge>
            )}
          </div>
        )
      },
    },
    {
      id: 'acciones',
      header: 'Acciones',
      align: 'right',
      cell: (a) => (
        <div className="flex justify-end gap-1">
          <Button
            asChild
            size="icon-sm"
            variant="ghost"
            aria-label={`Ver ficha de ${nombreVisibleAnimal(a)}`}
          >
            <Link to={`${BASE}/${a.idAnimal}`}>
              <Eye aria-hidden="true" />
            </Link>
          </Button>
          {puedeGestionar && !a.anulado && (
            <Button
              size="icon-sm"
              variant="ghost"
              aria-label={`Editar a ${nombreVisibleAnimal(a)}`}
              onClick={() => setAnimalEnEdicion(a)}
            >
              <Pencil aria-hidden="true" />
            </Button>
          )}
          {puedeAnular && !a.anulado && (
            <Button
              size="icon-sm"
              variant="ghost"
              className="text-danger hover:bg-danger-soft"
              aria-label={`Anular registro de ${nombreVisibleAnimal(a)}`}
              onClick={() => setAnimalPorAnular(a)}
            >
              <Ban aria-hidden="true" />
            </Button>
          )}
        </div>
      ),
    },
  ]

  return (
    <>
      <PageHeader
        title="Animales"
        description="Registro, identificación y seguimiento general de los animales ingresados en tu organización."
        actions={
          puedeGestionar && (
            <Button onClick={() => setModalRegistroAbierto(true)}>
              <Plus aria-hidden="true" /> Registrar ingreso
            </Button>
          )
        }
      />

      {sinSesion && (
        <Notification tone="info" title="Inicio de sesión pendiente" className="mb-6">
          Estas operaciones requieren un token JWT válido. Hasta que el módulo de seguridad conecte
          el inicio de sesión, la API responderá «No autorizado».
        </Notification>
      )}

      <div className="mb-6 flex flex-col gap-3 rounded-lg border border-border bg-surface p-4">
        <div className="grid gap-3 md:grid-cols-[1fr_14rem_14rem]">
          <SearchBar
            value={texto}
            onChange={setTexto}
            label="Buscar animales"
            placeholder="Buscar por nombre o código interno…"
          />

          <Select
            value={filtroEspecie}
            onValueChange={(v) => {
              setFiltroEspecie(v)
              setPagina(1)
            }}
          >
            <SelectTrigger aria-label="Filtrar por especie">
              <SelectValue placeholder="Todas las especies" />
            </SelectTrigger>
            <SelectContent>
              <SelectItem value={TODAS}>Todas las especies</SelectItem>
              {(especies.data?.items ?? []).map((e) => (
                <SelectItem key={e.idEspecie} value={String(e.idEspecie)}>
                  {e.nombreComun}
                </SelectItem>
              ))}
            </SelectContent>
          </Select>

          <Select
            value={filtroEstado}
            onValueChange={(v) => {
              setFiltroEstado(v)
              setPagina(1)
            }}
          >
            <SelectTrigger aria-label="Filtrar por estado general">
              <SelectValue placeholder="Todos los estados" />
            </SelectTrigger>
            <SelectContent>
              <SelectItem value={TODAS}>Todos los estados</SelectItem>
              {opciones(ESTADO_ANIMAL).map((o) => (
                <SelectItem key={o.value} value={o.value}>
                  {o.label}
                </SelectItem>
              ))}
            </SelectContent>
          </Select>
        </div>

        <div className="flex flex-wrap items-center justify-between gap-3">
          <div className="flex items-center gap-2">
            <Checkbox
              id={checkboxId}
              checked={incluirAnulados}
              onCheckedChange={(checked) => {
                setIncluirAnulados(checked === true)
                setPagina(1)
              }}
            />
            <Label htmlFor={checkboxId} className="text-sm font-normal text-muted-foreground">
              Incluir registros anulados
            </Label>
          </div>

          {hayFiltros && (
            <Button size="sm" variant="ghost" onClick={limpiarFiltros}>
              Limpiar filtros
            </Button>
          )}
        </div>
      </div>

      {listado.error ? (
        <ErrorAviso error={listado.error} que="los animales" onReintentar={listado.recargar} />
      ) : (
        <>
          {listado.data && (
            <p className="mb-3 text-[0.8125rem] text-muted-foreground tabular" aria-live="polite">
              {listado.data.total === 1 ? '1 animal' : `${listado.data.total} animales`}
              {busqueda && ` para «${busqueda}»`}
            </p>
          )}

          <DataTable
            caption="Animales de la organización"
            data={listado.data?.items ?? []}
            columns={columnas}
            getRowId={(a) => a.idAnimal}
            loading={listado.cargando && !listado.data}
            emptyTitle={
              hayFiltros ? 'Ningún animal coincide con los filtros' : 'Todavía no hay animales registrados'
            }
            emptyDescription={
              hayFiltros
                ? 'Prueba quitando algún filtro o cambiando el término de búsqueda.'
                : 'Registra el primer ingreso de fauna silvestre en tu organización.'
            }
            emptyAction={
              hayFiltros ? (
                <Button variant="outline" onClick={limpiarFiltros}>
                  Limpiar filtros
                </Button>
              ) : (
                puedeGestionar && (
                  <Button onClick={() => setModalRegistroAbierto(true)}>
                    <Plus aria-hidden="true" /> Registrar ingreso
                  </Button>
                )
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

      <AnimalFormModal
        open={modalRegistroAbierto}
        onOpenChange={setModalRegistroAbierto}
        idOrganizacion={idOrganizacion}
        onNoAutorizado={marcarSinSesion}
        onGuardado={() => {
          setPagina(1)
          listado.recargar()
        }}
      />

      <AnimalFormModal
        open={animalEnEdicion !== null}
        onOpenChange={(open) => !open && setAnimalEnEdicion(null)}
        idOrganizacion={idOrganizacion}
        animal={animalEnEdicion}
        onNoAutorizado={marcarSinSesion}
        onGuardado={(actualizado) => {
          listado.setData((prev) =>
            prev
              ? {
                  ...prev,
                  items: prev.items.map((x) =>
                    x.idAnimal === actualizado.idAnimal ? actualizado : x,
                  ),
                }
              : { items: [actualizado], total: 1, pagina: 1, tamanoPagina: TAMANO_PAGINA },
          )
        }}
      />

      <AnularAnimalModal
        animal={animalPorAnular}
        idOrganizacion={idOrganizacion}
        onClose={() => setAnimalPorAnular(null)}
        onNoAutorizado={marcarSinSesion}
        onAnulado={(anulado) => {
          listado.setData((prev) => {
            if (!prev) {
              return { items: [], total: 0, pagina: 1, tamanoPagina: TAMANO_PAGINA }
            }
            const items = incluirAnulados
              ? prev.items.map((x) => (x.idAnimal === anulado.idAnimal ? anulado : x))
              : prev.items.filter((x) => x.idAnimal !== anulado.idAnimal)
            return {
              ...prev,
              items,
              total: incluirAnulados ? prev.total : Math.max(0, prev.total - 1),
            }
          })
        }}
      />
    </>
  )
}
