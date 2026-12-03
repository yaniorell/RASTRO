import { useId, useState, type FormEvent } from 'react'
import { Button } from '@/components/ui/button'
import { Field } from '@/components/ui/field'
import { Modal } from '@/components/ui/modal'
import { Notification } from '@/components/ui/notification'
import { Textarea } from '@/components/ui/textarea'
import { toast } from '@/hooks/use-toast'
import { animalesService } from '../services/animales.service'
import { erroresDeCampo, esNoAutorizado, mensajeDeError } from '../services/api-errors'
import type { Animal, HistorialAnimal } from '../types/animales.types'
import { nombreVisibleAnimal } from './etiquetas'
import { validarEventoGeneral } from './validacion'

interface EventoGeneralModalProps {
  open: boolean
  onOpenChange: (open: boolean) => void
  idOrganizacion: number
  animal: Animal
  onRegistrado: (evento: HistorialAnimal) => void
  onNoAutorizado?: () => void
}

function EventoGeneralForm({
  idOrganizacion,
  animal,
  onClose,
  onRegistrado,
  onNoAutorizado,
}: {
  idOrganizacion: number
  animal: Animal
  onClose: () => void
  onRegistrado: (evento: HistorialAnimal) => void
  onNoAutorizado?: () => void
}) {
  const formId = useId()
  const [descripcion, setDescripcion] = useState('')
  const [errores, setErrores] = useState<Record<string, string>>({})
  const [errorGeneral, setErrorGeneral] = useState<string | null>(null)
  const [guardando, setGuardando] = useState(false)

  async function guardar(ev: FormEvent) {
    ev.preventDefault()

    const erroresLocales = validarEventoGeneral(descripcion)
    setErrores(erroresLocales)
    setErrorGeneral(null)
    if (Object.keys(erroresLocales).length > 0) return

    setGuardando(true)
    try {
      const creado = await animalesService.registrarEvento(idOrganizacion, animal.idAnimal, {
        descripcion: descripcion.trim(),
      })
      toast({ title: 'Evento general registrado', tone: 'success' })
      onRegistrado(creado)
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
        <Notification tone="danger" title="No se pudo registrar el evento">
          {errorGeneral}
        </Notification>
      )}

      <Field
        label="Descripción del evento"
        required
        error={errores.descripcion}
        hint="Entre 3 y 1000 caracteres. Solo notas administrativas o novedades generales (no registros clínicos)."
      >
        <Textarea
          rows={4}
          value={descripcion}
          onChange={(e) => setDescripcion(e.target.value)}
          maxLength={1000}
          placeholder="Ej.: Se asignó placa de identificación física en el área de ingreso."
        />
      </Field>

      <div className="flex justify-end gap-2 pt-2">
        <Button type="button" variant="ghost" onClick={onClose} disabled={guardando}>
          Cancelar
        </Button>
        <Button type="submit" loading={guardando}>
          Registrar evento
        </Button>
      </div>
    </form>
  )
}

export function EventoGeneralModal({
  open,
  onOpenChange,
  idOrganizacion,
  animal,
  onRegistrado,
  onNoAutorizado,
}: EventoGeneralModalProps) {
  return (
    <Modal
      open={open}
      onOpenChange={onOpenChange}
      title="Registrar evento general"
      description={`Se agregará una nota administrativa inmutable al historial de «${nombreVisibleAnimal(animal)}».`}
    >
      {open && (
        <EventoGeneralForm
          key={animal.idAnimal}
          idOrganizacion={idOrganizacion}
          animal={animal}
          onClose={() => onOpenChange(false)}
          onRegistrado={onRegistrado}
          onNoAutorizado={onNoAutorizado}
        />
      )}
    </Modal>
  )
}
