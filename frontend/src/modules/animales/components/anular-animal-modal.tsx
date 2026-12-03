import { useId, useState, type FormEvent } from 'react'
import { Button } from '@/components/ui/button'
import { Field } from '@/components/ui/field'
import { Modal } from '@/components/ui/modal'
import { Notification } from '@/components/ui/notification'
import { Textarea } from '@/components/ui/textarea'
import { toast } from '@/hooks/use-toast'
import { animalesService } from '../services/animales.service'
import { erroresDeCampo, esNoAutorizado, mensajeDeError } from '../services/api-errors'
import type { Animal } from '../types/animales.types'
import { nombreVisibleAnimal } from './etiquetas'
import { validarMotivoAnulacion } from './validacion'

interface AnularAnimalModalProps {
  animal: Animal | null
  idOrganizacion: number
  onClose: () => void
  onAnulado: (animal: Animal) => void
  onNoAutorizado?: () => void
}

function AnularAnimalForm({
  animal,
  idOrganizacion,
  onClose,
  onAnulado,
  onNoAutorizado,
}: {
  animal: Animal
  idOrganizacion: number
  onClose: () => void
  onAnulado: (animal: Animal) => void
  onNoAutorizado?: () => void
}) {
  const formId = useId()
  const [motivo, setMotivo] = useState('')
  const [errores, setErrores] = useState<Record<string, string>>({})
  const [errorGeneral, setErrorGeneral] = useState<string | null>(null)
  const [anulando, setAnulando] = useState(false)

  async function confirmar(ev: FormEvent) {
    ev.preventDefault()

    const erroresLocales = validarMotivoAnulacion(motivo)
    setErrores(erroresLocales)
    setErrorGeneral(null)
    if (Object.keys(erroresLocales).length > 0) return

    setAnulando(true)
    try {
      const actualizado = await animalesService.anular(idOrganizacion, animal.idAnimal, {
        motivo: motivo.trim(),
      })
      toast({ title: 'Registro de animal anulado', tone: 'success' })
      onAnulado(actualizado)
      onClose()
    } catch (error) {
      if (esNoAutorizado(error)) onNoAutorizado?.()
      setErrores(erroresDeCampo(error))
      setErrorGeneral(mensajeDeError(error))
    } finally {
      setAnulando(false)
    }
  }

  return (
    <form id={formId} onSubmit={confirmar} noValidate className="flex flex-col gap-4">
      {errorGeneral && (
        <Notification tone="danger" title="No se pudo anular el registro">
          {errorGeneral}
        </Notification>
      )}

      <Field
        label="Motivo de anulación"
        required
        error={errores.motivo}
        hint="Entre 5 y 500 caracteres. Quedará registrado con tu usuario y fecha."
      >
        <Textarea
          rows={3}
          value={motivo}
          onChange={(e) => setMotivo(e.target.value)}
          maxLength={500}
          placeholder="Ej.: Registro duplicado al momento del ingreso."
        />
      </Field>

      <div className="flex justify-end gap-2 pt-2">
        <Button type="button" variant="ghost" onClick={onClose} disabled={anulando}>
          Cancelar
        </Button>
        <Button type="submit" variant="danger" loading={anulando}>
          Confirmar anulación
        </Button>
      </div>
    </form>
  )
}

export function AnularAnimalModal({
  animal,
  idOrganizacion,
  onClose,
  onAnulado,
  onNoAutorizado,
}: AnularAnimalModalProps) {
  return (
    <Modal
      open={animal !== null}
      onOpenChange={(open) => !open && onClose()}
      title="Anular registro de animal"
      description={
        animal
          ? `Se anulará lógicamente a «${nombreVisibleAnimal(animal)}». El registro y su historial se conservarán para auditoría, pero no podrán volver a editarse.`
          : undefined
      }
    >
      {animal && (
        <AnularAnimalForm
          key={animal.idAnimal}
          animal={animal}
          idOrganizacion={idOrganizacion}
          onClose={onClose}
          onAnulado={onAnulado}
          onNoAutorizado={onNoAutorizado}
        />
      )}
    </Modal>
  )
}
