import { useId, useState, type FormEvent } from 'react'
import { Badge } from '@/components/ui/badge'
import { Button } from '@/components/ui/button'
import { Field } from '@/components/ui/field'
import { Modal } from '@/components/ui/modal'
import { Notification } from '@/components/ui/notification'
import { Textarea } from '@/components/ui/textarea'
import { toast } from '@/hooks/use-toast'
import { animalesService } from '../services/animales.service'
import { erroresDeCampo, esNoAutorizado, mensajeDeError } from '../services/api-errors'
import type { Animal, EstadoGeneralAnimal } from '../types/animales.types'
import { CampoSelect } from './campos'
import { ESTADO_ANIMAL, etiqueta, nombreVisibleAnimal, opciones } from './etiquetas'
import { validarCambioEstado } from './validacion'

interface CambiarEstadoModalProps {
  open: boolean
  onOpenChange: (open: boolean) => void
  idOrganizacion: number
  animal: Animal
  onActualizado: (animal: Animal) => void
  onNoAutorizado?: () => void
}

function CambiarEstadoForm({
  idOrganizacion,
  animal,
  onClose,
  onActualizado,
  onNoAutorizado,
}: {
  idOrganizacion: number
  animal: Animal
  onClose: () => void
  onActualizado: (animal: Animal) => void
  onNoAutorizado?: () => void
}) {
  const formId = useId()
  const [estadoNuevo, setEstadoNuevo] = useState<EstadoGeneralAnimal | undefined>(undefined)
  const [descripcion, setDescripcion] = useState('')
  const [errores, setErrores] = useState<Record<string, string>>({})
  const [errorGeneral, setErrorGeneral] = useState<string | null>(null)
  const [guardando, setGuardando] = useState(false)

  const estadoActual = etiqueta(ESTADO_ANIMAL, animal.estadoGeneral)
  const opcionesDisponibles = opciones(ESTADO_ANIMAL).filter(
    (o) => o.value !== animal.estadoGeneral,
  )

  async function guardar(ev: FormEvent) {
    ev.preventDefault()

    const erroresLocales = validarCambioEstado(
      { estadoNuevo, descripcion },
      animal.estadoGeneral,
    )
    setErrores(erroresLocales)
    setErrorGeneral(null)
    if (Object.keys(erroresLocales).length > 0 || !estadoNuevo) return

    setGuardando(true)
    try {
      const actualizado = await animalesService.cambiarEstado(idOrganizacion, animal.idAnimal, {
        estadoNuevo,
        descripcion: descripcion.trim(),
      })
      toast({ title: 'Estado general actualizado', tone: 'success' })
      onActualizado(actualizado)
      onClose()
    } catch (error) {
      if (esNoAutorizado(error)) onNoAutorizado?.()
      setErrores(erroresDeCampo(error))
      setErrorGeneral(mensajeDeError(error))
    } finally {
      setGuardando(false)
    }
  }

  return (
    <form id={formId} onSubmit={guardar} noValidate className="flex flex-col gap-4">
      {errorGeneral && (
        <Notification tone="danger" title="No se pudo cambiar el estado">
          {errorGeneral}
        </Notification>
      )}

      <div className="flex items-center gap-2 rounded-md border border-border bg-surface-sunken/60 px-3 py-2 text-sm">
        <span className="text-muted-foreground">Estado actual:</span>
        <Badge size="sm" tone={estadoActual.tone} dot>
          {estadoActual.label}
        </Badge>
      </div>

      <CampoSelect<EstadoGeneralAnimal>
        label="Nuevo estado"
        required
        value={estadoNuevo}
        onChange={setEstadoNuevo}
        opciones={opcionesDisponibles}
        error={errores.estadoNuevo}
        placeholder="Selecciona el nuevo estado"
      />

      <Field
        label="Motivo o descripción del cambio"
        required
        error={errores.descripcion}
        hint="Entre 3 y 1000 caracteres. Quedará registrado en el historial."
      >
        <Textarea
          rows={3}
          value={descripcion}
          onChange={(e) => setDescripcion(e.target.value)}
          maxLength={1000}
          placeholder="Ej.: Derivado al área de recuperación tras evaluación inicial."
        />
      </Field>

      <div className="flex justify-end gap-2 pt-2">
        <Button type="button" variant="ghost" onClick={onClose} disabled={guardando}>
          Cancelar
        </Button>
        <Button type="submit" loading={guardando}>
          Confirmar cambio de estado
        </Button>
      </div>
    </form>
  )
}

export function CambiarEstadoModal({
  open,
  onOpenChange,
  idOrganizacion,
  animal,
  onActualizado,
  onNoAutorizado,
}: CambiarEstadoModalProps) {
  return (
    <Modal
      open={open}
      onOpenChange={onOpenChange}
      title="Cambiar estado general"
      description={`Actualiza el estado de «${nombreVisibleAnimal(animal)}» dejando registro automático en el historial.`}
    >
      {open && (
        <CambiarEstadoForm
          key={`${animal.idAnimal}-${animal.estadoGeneral}`}
          idOrganizacion={idOrganizacion}
          animal={animal}
          onClose={() => onOpenChange(false)}
          onActualizado={onActualizado}
          onNoAutorizado={onNoAutorizado}
        />
      )}
    </Modal>
  )
}
