import { useState } from 'react'
import { ArrowRight, History, MessageSquarePlus, RefreshCw, Sparkles } from 'lucide-react'
import { Badge } from '@/components/ui/badge'
import { Button } from '@/components/ui/button'
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card'
import { EmptyState } from '@/components/ui/empty-state'
import { Skeleton } from '@/components/ui/skeleton'
import { useApiData } from '../hooks/use-api-data'
import { animalesService } from '../services/animales.service'
import type { Animal, HistorialAnimal } from '../types/animales.types'
import { CambiarEstadoModal } from './cambiar-estado-modal'
import { ErrorAviso } from './error-aviso'
import {
  ESTADO_ANIMAL,
  TIPO_EVENTO_ANIMAL,
  etiqueta,
  formatearFechaHora,
} from './etiquetas'
import { EventoGeneralModal } from './evento-general-modal'

interface HistorialAnimalSeccionProps {
  idOrganizacion: number
  animal: Animal
  puedeRegistrarEvento: boolean
  puedeCambiarEstado: boolean
  onEstadoCambiado: (animal: Animal) => void
  onNoAutorizado?: () => void
}

function esIngresoInicial(evento: HistorialAnimal): boolean {
  return evento.tipoEvento === 'status_change' && evento.estadoAnterior === null
}

function EventoItem({ evento }: { evento: HistorialAnimal }) {
  const inicial = esIngresoInicial(evento)
  const tipo = inicial
    ? { label: 'Ingreso inicial', tone: 'leaf' as const }
    : etiqueta(TIPO_EVENTO_ANIMAL, evento.tipoEvento)

  const estadoAnterior = evento.estadoAnterior
    ? etiqueta(ESTADO_ANIMAL, evento.estadoAnterior)
    : null
  const estadoNuevo = evento.estadoNuevo ? etiqueta(ESTADO_ANIMAL, evento.estadoNuevo) : null

  return (
    <li className="relative pl-7 pb-6 last:pb-0">
      <span
        aria-hidden="true"
        className="absolute top-1.5 left-0 flex size-4 items-center justify-center rounded-full border border-border-strong bg-surface"
      >
        {inicial ? (
          <Sparkles className="size-2.5 text-primary" />
        ) : evento.tipoEvento === 'status_change' ? (
          <RefreshCw className="size-2.5 text-primary" />
        ) : (
          <span className="size-1.5 rounded-full bg-muted-foreground" />
        )}
      </span>
      <span
        aria-hidden="true"
        className="absolute top-6 bottom-0 left-[7px] w-px bg-border last:hidden"
      />

      <div className="flex flex-col gap-2 rounded-md border border-border bg-surface p-4">
        <div className="flex flex-wrap items-center justify-between gap-2">
          <div className="flex flex-wrap items-center gap-2">
            <Badge size="sm" tone={tipo.tone}>
              {tipo.label}
            </Badge>
            {estadoAnterior && estadoNuevo && (
              <div className="flex flex-wrap items-center gap-1.5 text-xs">
                <Badge size="sm" tone={estadoAnterior.tone}>
                  {estadoAnterior.label}
                </Badge>
                <ArrowRight className="size-3.5 text-muted-foreground" aria-hidden="true" />
                <Badge size="sm" tone={estadoNuevo.tone} dot>
                  {estadoNuevo.label}
                </Badge>
              </div>
            )}
            {!estadoAnterior && estadoNuevo && (
              <Badge size="sm" tone={estadoNuevo.tone} dot>
                {estadoNuevo.label}
              </Badge>
            )}
          </div>
          <time className="text-xs text-muted-foreground tabular" dateTime={evento.fechaEvento}>
            {formatearFechaHora(evento.fechaEvento)}
          </time>
        </div>

        <p className="text-sm whitespace-pre-line">{evento.descripcion}</p>

        <p className="text-xs text-muted-foreground">
          Registrado por:{' '}
          <span className="font-medium text-foreground">
            {evento.nombreUsuario ?? `Usuario #${evento.idUsuario}`}
          </span>
        </p>
      </div>
    </li>
  )
}

export function HistorialAnimalSeccion({
  idOrganizacion,
  animal,
  puedeRegistrarEvento,
  puedeCambiarEstado,
  onEstadoCambiado,
  onNoAutorizado,
}: HistorialAnimalSeccionProps) {
  const [modalEventoAbierto, setModalEventoAbierto] = useState(false)
  const [modalEstadoAbierto, setModalEstadoAbierto] = useState(false)

  const historial = useApiData(
    (signal) => animalesService.historial(idOrganizacion, animal.idAnimal, { signal }),
    [idOrganizacion, animal.idAnimal],
  )

  return (
    <>
      <Card className="mt-6">
        <CardHeader>
          <div className="flex flex-col gap-3 sm:flex-row sm:items-center sm:justify-between">
            <div>
              <CardTitle className="flex items-center gap-2">
                <History className="size-5 text-primary" aria-hidden="true" />
                Historial general y estado
              </CardTitle>
              <CardDescription>
                Registro cronológico inmutable de eventos administrativos y cambios de estado.
              </CardDescription>
            </div>

            {!animal.anulado && (puedeRegistrarEvento || puedeCambiarEstado) && (
              <div className="flex flex-wrap gap-2">
                {puedeRegistrarEvento && (
                  <Button variant="outline" onClick={() => setModalEventoAbierto(true)}>
                    <MessageSquarePlus aria-hidden="true" /> Registrar evento
                  </Button>
                )}
                {puedeCambiarEstado && (
                  <Button onClick={() => setModalEstadoAbierto(true)}>
                    <RefreshCw aria-hidden="true" /> Cambiar estado
                  </Button>
                )}
              </div>
            )}
          </div>
        </CardHeader>

        <CardContent>
          {historial.error ? (
            <ErrorAviso
              error={historial.error}
              que="el historial del animal"
              onReintentar={historial.recargar}
            />
          ) : historial.cargando && !historial.data ? (
            <div className="flex flex-col gap-3" aria-label="Cargando historial">
              <Skeleton className="h-20 rounded-md" />
              <Skeleton className="h-20 rounded-md" />
            </div>
          ) : !historial.data || historial.data.length === 0 ? (
            <EmptyState
              title="Sin eventos registrados"
              description="Todavía no existen eventos administrativos en el historial de este animal."
            />
          ) : (
            <ol className="flex flex-col">
              {historial.data.map((evento) => (
                <EventoItem key={evento.idHistorial} evento={evento} />
              ))}
            </ol>
          )}
        </CardContent>
      </Card>

      <EventoGeneralModal
        open={modalEventoAbierto}
        onOpenChange={setModalEventoAbierto}
        idOrganizacion={idOrganizacion}
        animal={animal}
        onNoAutorizado={onNoAutorizado}
        onRegistrado={(creado) => {
          historial.setData((prev) => [creado, ...(prev ?? [])])
        }}
      />

      <CambiarEstadoModal
        open={modalEstadoAbierto}
        onOpenChange={setModalEstadoAbierto}
        idOrganizacion={idOrganizacion}
        animal={animal}
        onNoAutorizado={onNoAutorizado}
        onActualizado={(actualizado) => {
          onEstadoCambiado(actualizado)
          historial.recargar()
        }}
      />
    </>
  )
}
