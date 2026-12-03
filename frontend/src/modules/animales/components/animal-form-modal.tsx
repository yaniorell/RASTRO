import { useId, useState, type FormEvent } from 'react'
import { Button } from '@/components/ui/button'
import { Field } from '@/components/ui/field'
import { Input } from '@/components/ui/input'
import { Modal } from '@/components/ui/modal'
import { Notification } from '@/components/ui/notification'
import { Textarea } from '@/components/ui/textarea'
import { toast } from '@/hooks/use-toast'
import { useApiData } from '../hooks/use-api-data'
import { animalesService, especiesService } from '../services/animales.service'
import { erroresDeCampo, esNoAutorizado, mensajeDeError } from '../services/api-errors'
import type { Animal, AnimalInput, SexoAnimal } from '../types/animales.types'
import { CampoSelect } from './campos'
import { SEXO_ANIMAL, normalizarOpcional, opciones } from './etiquetas'
import { fechaHoyIso, validarAnimalInput } from './validacion'

const SIN_ESPECIE = '__ninguna__'

interface AnimalFormModalProps {
  open: boolean
  onOpenChange: (open: boolean) => void
  idOrganizacion: number
  /** Si se pasa, el modal edita ese animal; si es null/undefined, registra uno nuevo. */
  animal?: Animal | null
  onGuardado: (animal: Animal, modo: 'crear' | 'editar') => void
  onNoAutorizado?: () => void
}

function crearInicial(animal?: Animal | null): AnimalInput {
  if (!animal) {
    return {
      idEspecie: null,
      codigoInterno: '',
      nombre: '',
      sexo: 'desconocido',
      edadAproximada: '',
      fechaIngreso: fechaHoyIso(),
      origenIngreso: '',
      descripcionRescate: '',
    }
  }
  return {
    idEspecie: animal.idEspecie,
    codigoInterno: animal.codigoInterno ?? '',
    nombre: animal.nombre ?? '',
    sexo: animal.sexo,
    edadAproximada: animal.edadAproximada ?? '',
    fechaIngreso: animal.fechaIngreso,
    origenIngreso: animal.origenIngreso ?? '',
    descripcionRescate: animal.descripcionRescate ?? '',
  }
}

function AnimalFormContenido({
  idOrganizacion,
  animal,
  onClose,
  onGuardado,
  onNoAutorizado,
}: {
  idOrganizacion: number
  animal?: Animal | null
  onClose: () => void
  onGuardado: (animal: Animal, modo: 'crear' | 'editar') => void
  onNoAutorizado?: () => void
}) {
  const formId = useId()
  const modo: 'crear' | 'editar' = animal ? 'editar' : 'crear'

  const [valor, setValor] = useState<AnimalInput>(() => crearInicial(animal))
  const [errores, setErrores] = useState<Record<string, string>>({})
  const [errorGeneral, setErrorGeneral] = useState<string | null>(null)
  const [guardando, setGuardando] = useState(false)

  const especies = useApiData(
    (signal) => especiesService.listar({ activo: true, tamanoPagina: 100 }, { signal }),
    [],
  )

  function cambiar(parcial: Partial<AnimalInput>) {
    setValor((prev) => ({ ...prev, ...parcial }))
  }

  async function guardar(ev: FormEvent) {
    ev.preventDefault()
    const erroresLocales = validarAnimalInput(valor)
    setErrores(erroresLocales)
    setErrorGeneral(null)
    if (Object.keys(erroresLocales).length > 0) return

    const payload: AnimalInput = {
      idEspecie: valor.idEspecie ?? null,
      codigoInterno: normalizarOpcional(valor.codigoInterno),
      nombre: normalizarOpcional(valor.nombre),
      sexo: valor.sexo,
      edadAproximada: normalizarOpcional(valor.edadAproximada),
      fechaIngreso: valor.fechaIngreso.trim(),
      origenIngreso: normalizarOpcional(valor.origenIngreso),
      descripcionRescate: normalizarOpcional(valor.descripcionRescate),
    }

    setGuardando(true)
    try {
      const resultado =
        modo === 'crear'
          ? await animalesService.registrar(idOrganizacion, payload)
          : await animalesService.actualizar(idOrganizacion, animal!.idAnimal, payload)

      toast({
        title: modo === 'crear' ? 'Animal registrado' : 'Datos del animal actualizados',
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

  const opcionesEspecie = [
    { value: SIN_ESPECIE, label: 'Sin especie asignada' },
    ...(especies.data?.items ?? []).map((e) => ({
      value: String(e.idEspecie),
      label: e.nombreCientifico ? `${e.nombreComun} (${e.nombreCientifico})` : e.nombreComun,
    })),
  ]

  if (
    animal?.idEspecie &&
    animal.nombreEspecie &&
    !opcionesEspecie.some((o) => o.value === String(animal.idEspecie))
  ) {
    opcionesEspecie.push({
      value: String(animal.idEspecie),
      label: animal.nombreCientifico
        ? `${animal.nombreEspecie} (${animal.nombreCientifico})`
        : animal.nombreEspecie,
    })
  }

  return (
    <form id={formId} onSubmit={guardar} noValidate className="flex flex-col gap-4">
      {errorGeneral && (
        <Notification tone="danger" title="No se pudo guardar">
          {errorGeneral}
        </Notification>
      )}

      <div className="grid gap-4 sm:grid-cols-2">
        <CampoSelect
          label="Especie"
          value={valor.idEspecie ? String(valor.idEspecie) : SIN_ESPECIE}
          onChange={(v) => cambiar({ idEspecie: v === SIN_ESPECIE ? null : Number(v) })}
          opciones={opcionesEspecie}
          error={errores.idEspecie}
          hint={
            especies.error
              ? 'No se pudo cargar el catálogo de especies; puedes dejarlo sin asignar.'
              : 'Opcional si aún no se identifica la especie.'
          }
        />

        <Field
          label="Código interno"
          error={errores.codigoInterno}
          hint="Opcional. Único dentro de tu organización."
        >
          <Input
            value={valor.codigoInterno ?? ''}
            onChange={(e) => cambiar({ codigoInterno: e.target.value })}
            maxLength={50}
            placeholder="Ej.: TAP-014"
          />
        </Field>
      </div>

      <div className="grid gap-4 sm:grid-cols-2">
        <Field label="Nombre" error={errores.nombre} hint="Opcional.">
          <Input
            value={valor.nombre ?? ''}
            onChange={(e) => cambiar({ nombre: e.target.value })}
            maxLength={100}
            placeholder="Ej.: Kiri"
          />
        </Field>

        <CampoSelect<SexoAnimal>
          label="Sexo"
          required
          value={valor.sexo}
          onChange={(sexo) => cambiar({ sexo })}
          opciones={opciones(SEXO_ANIMAL)}
          error={errores.sexo}
        />
      </div>

      <div className="grid gap-4 sm:grid-cols-2">
        <Field label="Edad aproximada" error={errores.edadAproximada} hint="Opcional.">
          <Input
            value={valor.edadAproximada ?? ''}
            onChange={(e) => cambiar({ edadAproximada: e.target.value })}
            maxLength={50}
            placeholder="Ej.: Juvenil, 2 años aprox."
          />
        </Field>

        <Field label="Fecha de ingreso" required error={errores.fechaIngreso}>
          <Input
            type="date"
            value={valor.fechaIngreso}
            max={fechaHoyIso()}
            onChange={(e) => cambiar({ fechaIngreso: e.target.value })}
          />
        </Field>
      </div>

      <Field
        label="Procedencia del ingreso"
        error={errores.origenIngreso}
        hint="Opcional. Evita direcciones exactas si la especie es vulnerable."
      >
        <Input
          value={valor.origenIngreso ?? ''}
          onChange={(e) => cambiar({ origenIngreso: e.target.value })}
          maxLength={200}
          placeholder="Ej.: Rescate en zona norte / entrega voluntaria"
        />
      </Field>

      <Field
        label="Descripción del rescate"
        error={errores.descripcionRescate}
        hint="Opcional. Contexto general del hallazgo e ingreso (máx. 4000 caracteres)."
      >
        <Textarea
          rows={4}
          value={valor.descripcionRescate ?? ''}
          onChange={(e) => cambiar({ descripcionRescate: e.target.value })}
          maxLength={4000}
        />
      </Field>

      <div className="flex justify-end gap-2 pt-2">
        <Button type="button" variant="ghost" onClick={onClose} disabled={guardando}>
          Cancelar
        </Button>
        <Button type="submit" loading={guardando}>
          {modo === 'crear' ? 'Registrar ingreso' : 'Guardar cambios'}
        </Button>
      </div>
    </form>
  )
}

export function AnimalFormModal({
  open,
  onOpenChange,
  idOrganizacion,
  animal,
  onGuardado,
  onNoAutorizado,
}: AnimalFormModalProps) {
  const modo: 'crear' | 'editar' = animal ? 'editar' : 'crear'

  return (
    <Modal
      open={open}
      onOpenChange={onOpenChange}
      title={modo === 'crear' ? 'Registrar ingreso de animal' : 'Editar identificación y rescate'}
      description={
        modo === 'crear'
          ? 'El animal ingresará con estado «Bajo gestión» y su evento inicial en el historial.'
          : 'Solo se modifican datos de identificación y rescate. El estado general se gestiona por separado.'
      }
      size="lg"
    >
      {open && (
        <AnimalFormContenido
          key={animal ? `edit-${animal.idAnimal}` : 'create'}
          idOrganizacion={idOrganizacion}
          animal={animal}
          onClose={() => onOpenChange(false)}
          onGuardado={onGuardado}
          onNoAutorizado={onNoAutorizado}
        />
      )}
    </Modal>
  )
}
