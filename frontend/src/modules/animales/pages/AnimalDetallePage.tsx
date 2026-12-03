import { useCallback, useState } from 'react'
import { Link, useOutletContext, useParams } from 'react-router-dom'
import { ArrowLeft, Ban, Pencil } from 'lucide-react'
import { PageHeader } from '@/components/shared/page-header'
import { Badge } from '@/components/ui/badge'
import { Button } from '@/components/ui/button'
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card'
import { EmptyState } from '@/components/ui/empty-state'
import { Notification } from '@/components/ui/notification'
import { Skeleton } from '@/components/ui/skeleton'
import type { UsuarioSesion } from '@/types/auth'
import type { Rol } from '@/types/domain'
import { AnimalFormModal } from '../components/animal-form-modal'
import { AnularAnimalModal } from '../components/anular-animal-modal'
import { ErrorAviso } from '../components/error-aviso'
import { HistorialAnimalSeccion } from '../components/historial-animal-seccion'
import {
  ESTADO_ANIMAL,
  SEXO_ANIMAL,
  etiqueta,
  formatearFecha,
  formatearFechaHora,
  nombreVisibleAnimal,
} from '../components/etiquetas'
import { useApiData } from '../hooks/use-api-data'
import { animalesService } from '../services/animales.service'
import { esNoAutorizado } from '../services/api-errors'

const BASE = '/dashboard/animales'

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

function Dato({ label, value }: { label: string; value: string }) {
  return (
    <div className="flex flex-col gap-0.5">
      <dt className="text-xs text-muted-foreground">{label}</dt>
      <dd className="text-sm font-medium">{value}</dd>
    </div>
  )
}

/** Ficha individual del animal: identificación, rescate, estado general y acceso al historial. */
export default function AnimalDetallePage() {
  const { id } = useParams()
  const idAnimal = Number(id)
  const idValido = Number.isInteger(idAnimal) && idAnimal > 0

  const { user: usuario } = useOutletContext<{ user: UsuarioSesion }>()
  const idOrganizacion = usuario.idOrganizacion
  const puedeGestionar = ROLES_GESTION.includes(usuario.rol)
  const puedeAnular = ROLES_ANULACION.includes(usuario.rol)

  const [sinSesionAccion, setSinSesionAccion] = useState(false)
  const marcarSinSesion = useCallback(() => setSinSesionAccion(true), [])

  const [editando, setEditando] = useState(false)
  const [anulando, setAnulando] = useState(false)

  const ficha = useApiData(
    (signal) =>
      idOrganizacion && idValido
        ? animalesService.obtener(idOrganizacion, idAnimal, { signal })
        : Promise.reject(new Error('Identificador de animal inválido.')),
    [idOrganizacion, idAnimal, idValido],
  )

  const sinSesion = sinSesionAccion || esNoAutorizado(ficha.error)

  if (!idOrganizacion || !puedeGestionar) {
    return (
      <EmptyState
        title="Acceso restringido al personal de la organización"
        description="Solo los miembros autorizados pueden consultar la ficha de un animal."
      />
    )
  }

  if (!idValido) {
    return (
      <EmptyState
        title="Animal no encontrado"
        description="El identificador indicado en la ruta no es válido."
        action={
          <Button asChild variant="outline">
            <Link to={BASE}>Volver al listado</Link>
          </Button>
        }
      />
    )
  }

  if (ficha.cargando && !ficha.data) {
    return (
      <div className="flex flex-col gap-6">
        <Skeleton className="h-14 w-72" />
        <div className="grid gap-6 lg:grid-cols-2">
          <Skeleton className="h-64 rounded-lg" />
          <Skeleton className="h-64 rounded-lg" />
        </div>
      </div>
    )
  }

  if (ficha.error) {
    return (
      <div className="flex flex-col gap-4">
        <Button asChild variant="ghost" className="self-start">
          <Link to={BASE}>
            <ArrowLeft aria-hidden="true" /> Volver a animales
          </Link>
        </Button>
        <ErrorAviso error={ficha.error} que="la ficha del animal" onReintentar={ficha.recargar} />
      </div>
    )
  }

  const animal = ficha.data
  if (!animal) return null

  const estado = etiqueta(ESTADO_ANIMAL, animal.estadoGeneral)
  const sexo = etiqueta(SEXO_ANIMAL, animal.sexo)

  return (
    <>
      <PageHeader
        title={nombreVisibleAnimal(animal)}
        description={
          animal.nombreEspecie
            ? animal.nombreCientifico
              ? `${animal.nombreEspecie} (${animal.nombreCientifico})`
              : animal.nombreEspecie
            : 'Especie aún sin asignar'
        }
        meta={
          <div className="flex flex-wrap items-center gap-2">
            <Badge tone={estado.tone} dot>
              {estado.label}
            </Badge>
            {animal.anulado && <Badge tone="danger">Anulado</Badge>}
          </div>
        }
        actions={
          <>
            <Button asChild variant="outline">
              <Link to={BASE}>
                <ArrowLeft aria-hidden="true" /> Volver
              </Link>
            </Button>
            {puedeGestionar && !animal.anulado && (
              <Button variant="outline" onClick={() => setEditando(true)}>
                <Pencil aria-hidden="true" /> Editar
              </Button>
            )}
            {puedeAnular && !animal.anulado && (
              <Button variant="danger" onClick={() => setAnulando(true)}>
                <Ban aria-hidden="true" /> Anular registro
              </Button>
            )}
          </>
        }
      />

      {sinSesion && (
        <Notification tone="info" title="Inicio de sesión pendiente" className="mb-6">
          Esta sección requiere una sesión con token JWT para consultar o actualizar la ficha.
        </Notification>
      )}

      {animal.anulado && (
        <Notification tone="danger" title="Registro anulado lógicamente" className="mb-6">
          <p>
            <strong>Motivo:</strong> {animal.motivoAnulacion ?? 'No especificado'}
          </p>
          <p className="mt-1 text-xs">
            Anulado el {formatearFechaHora(animal.fechaAnulacion)}
            {animal.nombreUsuarioAnulacion ? ` por ${animal.nombreUsuarioAnulacion}` : ''}. No se
            permiten ediciones ni cambios de estado.
          </p>
        </Notification>
      )}

      <div className="grid gap-6 lg:grid-cols-2">
        <Card>
          <CardHeader>
            <div>
              <CardTitle>Identificación</CardTitle>
              <CardDescription>Datos básicos del ejemplar dentro de la organización.</CardDescription>
            </div>
          </CardHeader>
          <CardContent>
            <dl className="grid gap-4 sm:grid-cols-2">
              <Dato label="Nombre" value={animal.nombre ?? 'Sin nombre'} />
              <Dato label="Código interno" value={animal.codigoInterno ?? 'Sin código'} />
              <Dato label="Especie" value={animal.nombreEspecie ?? 'Sin asignar'} />
              <Dato label="Nombre científico" value={animal.nombreCientifico ?? '—'} />
              <Dato label="Sexo" value={sexo.label} />
              <Dato label="Edad aproximada" value={animal.edadAproximada ?? 'No especificada'} />
            </dl>
          </CardContent>
        </Card>

        <Card>
          <CardHeader>
            <div>
              <CardTitle>Ingreso y rescate</CardTitle>
              <CardDescription>Información conocida al momento del ingreso.</CardDescription>
            </div>
          </CardHeader>
          <CardContent className="flex flex-col gap-4">
            <dl className="grid gap-4 sm:grid-cols-2">
              <Dato label="Fecha de ingreso" value={formatearFecha(animal.fechaIngreso)} />
              <Dato
                label="Procedencia del ingreso"
                value={animal.origenIngreso ?? 'No especificada'}
              />
            </dl>
            <div className="flex flex-col gap-1">
              <p className="text-xs text-muted-foreground">Descripción del rescate</p>
              <p className="text-sm whitespace-pre-line">
                {animal.descripcionRescate ?? 'Sin descripción registrada.'}
              </p>
            </div>
            <dl className="grid gap-4 border-t border-border pt-3 sm:grid-cols-2">
              <Dato label="Registrado el" value={formatearFechaHora(animal.fechaCreacion)} />
              <Dato
                label="Última actualización"
                value={formatearFechaHora(animal.fechaActualizacion)}
              />
            </dl>
          </CardContent>
        </Card>
      </div>

      <HistorialAnimalSeccion
        idOrganizacion={idOrganizacion}
        animal={animal}
        puedeRegistrarEvento={puedeGestionar}
        puedeCambiarEstado={puedeAnular}
        onEstadoCambiado={(actualizado) => ficha.setData(() => actualizado)}
        onNoAutorizado={marcarSinSesion}
      />

      <AnimalFormModal
        open={editando}
        onOpenChange={setEditando}
        idOrganizacion={idOrganizacion}
        animal={animal}
        onNoAutorizado={marcarSinSesion}
        onGuardado={(actualizado) => ficha.setData(() => actualizado)}
      />

      <AnularAnimalModal
        animal={anulando ? animal : null}
        idOrganizacion={idOrganizacion}
        onClose={() => setAnulando(false)}
        onNoAutorizado={marcarSinSesion}
        onAnulado={(anulado) => ficha.setData(() => anulado)}
      />
    </>
  )
}
