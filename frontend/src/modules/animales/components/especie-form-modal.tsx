import { useId, useState, type FormEvent } from 'react'
import { Button } from '@/components/ui/button'
import { Field } from '@/components/ui/field'
import { Input } from '@/components/ui/input'
import { Modal } from '@/components/ui/modal'
import { Notification } from '@/components/ui/notification'
import { toast } from '@/hooks/use-toast'
import { especiesService } from '../services/animales.service'
import { erroresDeCampo, esNoAutorizado, mensajeDeError } from '../services/api-errors'
import type { Especie, EspecieInput } from '../types/animales.types'
import { normalizarOpcional } from './etiquetas'
import { validarEspecieInput } from './validacion'

interface EspecieFormModalProps {
  open: boolean
  onOpenChange: (open: boolean) => void
  especie?: Especie | null
  onGuardado: (especie: Especie, modo: 'crear' | 'editar') => void
  onNoAutorizado?: () => void
}

function EspecieFormContenido({
  especie,
  onClose,
  onGuardado,
  onNoAutorizado,
}: {
  especie?: Especie | null
  onClose: () => void
  onGuardado: (especie: Especie, modo: 'crear' | 'editar') => void
  onNoAutorizado?: () => void
}) {
  const formId = useId()
  const modo: 'crear' | 'editar' = especie ? 'editar' : 'crear'

  const [nombreComun, setNombreComun] = useState(() => especie?.nombreComun ?? '')
  const [nombreCientifico, setNombreCientifico] = useState(
    () => especie?.nombreCientifico ?? '',
  )
  const [errores, setErrores] = useState<Record<string, string>>({})
  const [errorGeneral, setErrorGeneral] = useState<string | null>(null)
  const [guardando, setGuardando] = useState(false)

  async function guardar(ev: FormEvent) {
    ev.preventDefault()

    const payload: EspecieInput = {
      nombreComun: nombreComun.trim(),
      nombreCientifico: normalizarOpcional(nombreCientifico),
    }

    const erroresLocales = validarEspecieInput(payload)
    setErrores(erroresLocales)
    setErrorGeneral(null)
    if (Object.keys(erroresLocales).length > 0) return

    setGuardando(true)
    try {
      const resultado =
        modo === 'crear'
          ? await especiesService.crear(payload)
          : await especiesService.actualizar(especie!.idEspecie, payload)

      toast({
        title: modo === 'crear' ? 'Especie registrada' : 'Especie actualizada',
        tone: 'success',
      })
      onGuardado(resultado, modo)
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
        <Notification tone="danger" title="No se pudo guardar">
          {errorGeneral}
        </Notification>
      )}

      <Field
        label="Nombre común"
        required
        error={errores.nombreComun}
        hint="Entre 2 y 150 caracteres. Debe ser único en el catálogo."
      >
        <Input
          value={nombreComun}
          onChange={(e) => setNombreComun(e.target.value)}
          maxLength={150}
          placeholder="Ej.: Tapir amazónico"
        />
      </Field>

      <Field
        label="Nombre científico"
        error={errores.nombreCientifico}
        hint="Opcional (máx. 200 caracteres). Si se indica, debe ser único."
      >
        <Input
          value={nombreCientifico}
          onChange={(e) => setNombreCientifico(e.target.value)}
          maxLength={200}
          placeholder="Ej.: Tapirus terrestris"
        />
      </Field>

      <div className="flex justify-end gap-2 pt-2">
        <Button type="button" variant="ghost" onClick={onClose} disabled={guardando}>
          Cancelar
        </Button>
        <Button type="submit" loading={guardando}>
          {modo === 'crear' ? 'Registrar especie' : 'Guardar cambios'}
        </Button>
      </div>
    </form>
  )
}

export function EspecieFormModal({
  open,
  onOpenChange,
  especie,
  onGuardado,
  onNoAutorizado,
}: EspecieFormModalProps) {
  const modo: 'crear' | 'editar' = especie ? 'editar' : 'crear'

  return (
    <Modal
      open={open}
      onOpenChange={onOpenChange}
      title={modo === 'crear' ? 'Registrar especie' : 'Editar especie'}
      description="Catálogo global compartido entre todas las organizaciones de la plataforma."
    >
      {open && (
        <EspecieFormContenido
          key={especie ? `edit-${especie.idEspecie}` : 'create'}
          especie={especie}
          onClose={() => onOpenChange(false)}
          onGuardado={onGuardado}
          onNoAutorizado={onNoAutorizado}
        />
      )}
    </Modal>
  )
}
