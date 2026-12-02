import { useEffect, useId, useState, type ComponentType, type FormEvent } from 'react'
import { Pencil, Plus, Trash2 } from 'lucide-react'
import { Button } from '@/components/ui/button'
import { ConfirmDialog } from '@/components/ui/confirm-dialog'
import { DataTable, type DataTableColumn } from '@/components/ui/data-table'
import { Modal } from '@/components/ui/modal'
import { Notification } from '@/components/ui/notification'
import { toast } from '@/hooks/use-toast'
import { useApiData } from '../../hooks/use-api-data'
import { erroresDeCampo, esNoAutorizado, mensajeDeError } from '../../services/api-errors'
import type { RecursoDeGestion } from '../../services/organizaciones.service'
import { ErrorAviso } from '../error-aviso'

export type ModoFormulario = 'crear' | 'editar'
export type Errores = Record<string, string>

/** Props que recibe el formulario propio de cada recurso. */
export interface CamposProps<TInput> {
  valor: TInput
  cambiar: (parcial: Partial<TInput>) => void
  errores: Errores
  modo: ModoFormulario
}

export interface TextosRecurso {
  /** «las necesidades» (para mensajes de carga). */
  que: string
  nuevo: string
  editar: string
  eliminar: string
  creado: string
  actualizado: string
  eliminado: string
  vacioTitulo: string
  vacioDescripcion: string
}

/** Props de cada pestaña de gestión (publicaciones, campañas, necesidades, canales). */
export interface GestionProps {
  idOrganizacion: number
  /** Se llama cuando la API responde 401 (sin sesión) al listar, guardar o borrar. */
  onNoAutorizado?: () => void
}

interface GestionRecursoProps<T, TInput> extends GestionProps {
  recurso: RecursoDeGestion<T, TInput>
  textos: TextosRecurso
  getId: (item: T) => number
  columnas: DataTableColumn<T>[]
  /** Valores iniciales del formulario de creación. */
  vacio: () => TInput
  /** Convierte un registro existente en valores del formulario de edición. */
  aInput: (item: T) => TInput
  /** Validación en el navegador (la API vuelve a validar). */
  validar: (valor: TInput, modo: ModoFormulario) => Errores
  /** Limpia los valores antes de enviarlos (trim, vacíos → null…). */
  preparar?: (valor: TInput, modo: ModoFormulario) => TInput
  /** Texto que identifica el registro en la confirmación de borrado. */
  describir: (item: T) => string
  Campos: ComponentType<CamposProps<TInput>>
}

type Edicion<T, TInput> = { modo: 'crear'; valor: TInput } | { modo: 'editar'; item: T; valor: TInput }

/**
 * CRUD genérico de un recurso de gestión: tabla + crear/editar en un modal +
 * confirmación de borrado. Lo usan necesidades, publicaciones, campañas y canales.
 */
export function GestionRecurso<T, TInput>({
  idOrganizacion,
  recurso,
  textos,
  getId,
  columnas,
  vacio,
  aInput,
  validar,
  preparar,
  describir,
  Campos,
  onNoAutorizado,
}: GestionRecursoProps<T, TInput>) {
  const formId = useId()
  const lista = useApiData((signal) => recurso.listar(idOrganizacion, { signal }), [idOrganizacion])

  // Avisamos al padre si el listado falló por falta de sesión (401).
  useEffect(() => {
    if (esNoAutorizado(lista.error)) onNoAutorizado?.()
  }, [lista.error, onNoAutorizado])

  /** Revisa un error de guardar/borrar: si es 401, avisa al padre. */
  function revisarAcceso(error: unknown) {
    if (esNoAutorizado(error)) onNoAutorizado?.()
  }

  const [edicion, setEdicion] = useState<Edicion<T, TInput> | null>(null)
  const [errores, setErrores] = useState<Errores>({})
  const [errorGeneral, setErrorGeneral] = useState<string | null>(null)
  const [guardando, setGuardando] = useState(false)

  const [porEliminar, setPorEliminar] = useState<T | null>(null)
  const [eliminando, setEliminando] = useState(false)

  function abrir(nueva: Edicion<T, TInput>) {
    setErrores({})
    setErrorGeneral(null)
    setEdicion(nueva)
  }

  function cambiar(parcial: Partial<TInput>) {
    setEdicion((e) => (e ? { ...e, valor: { ...e.valor, ...parcial } } : e))
  }

  async function guardar(ev: FormEvent) {
    ev.preventDefault()
    if (!edicion) return
    const erroresLocales = validar(edicion.valor, edicion.modo)
    setErrores(erroresLocales)
    setErrorGeneral(null)
    if (Object.keys(erroresLocales).length > 0) return

    const datos = preparar ? preparar(edicion.valor, edicion.modo) : edicion.valor
    setGuardando(true)
    try {
      if (edicion.modo === 'crear') {
        const creado = await recurso.crear(idOrganizacion, datos)
        lista.setData((prev) => [creado, ...(prev ?? [])])
        toast({ title: textos.creado, tone: 'success' })
      } else {
        const id = getId(edicion.item)
        const actualizado = await recurso.actualizar(idOrganizacion, id, datos)
        lista.setData((prev) => (prev ?? []).map((x) => (getId(x) === id ? actualizado : x)))
        toast({ title: textos.actualizado, tone: 'success' })
      }
      setEdicion(null)
    } catch (error) {
      revisarAcceso(error)
      // Los errores por campo van bajo cada campo; el detail, arriba del formulario.
      setErrores(erroresDeCampo(error))
      setErrorGeneral(mensajeDeError(error))
    } finally {
      setGuardando(false)
    }
  }

  async function eliminar() {
    if (!porEliminar) return
    const id = getId(porEliminar)
    setEliminando(true)
    try {
      await recurso.eliminar(idOrganizacion, id)
      lista.setData((prev) => (prev ?? []).filter((x) => getId(x) !== id))
      toast({ title: textos.eliminado, tone: 'success' })
      setPorEliminar(null)
    } catch (error) {
      revisarAcceso(error)
      toast({ title: `No se pudo ${textos.eliminar.toLowerCase()}`, description: mensajeDeError(error), tone: 'danger' })
    } finally {
      setEliminando(false)
    }
  }

  const columnaAcciones: DataTableColumn<T> = {
    id: 'acciones',
    header: 'Acciones',
    align: 'right',
    cell: (item) => (
      <div className="flex justify-end gap-1">
        <Button
          size="icon-sm"
          variant="ghost"
          aria-label={`${textos.editar}: ${describir(item)}`}
          onClick={() => abrir({ modo: 'editar', item, valor: aInput(item) })}
        >
          <Pencil aria-hidden="true" />
        </Button>
        <Button
          size="icon-sm"
          variant="ghost"
          className="text-danger hover:bg-danger-soft"
          aria-label={`${textos.eliminar}: ${describir(item)}`}
          onClick={() => setPorEliminar(item)}
        >
          <Trash2 aria-hidden="true" />
        </Button>
      </div>
    ),
  }

  const botonNuevo = (
    <Button onClick={() => abrir({ modo: 'crear', valor: vacio() })}>
      <Plus aria-hidden="true" /> {textos.nuevo}
    </Button>
  )

  return (
    <div className="flex flex-col gap-4">
      {lista.error ? (
        <ErrorAviso error={lista.error} que={textos.que} onReintentar={lista.recargar} />
      ) : (
        <>
          <div className="flex justify-end">{botonNuevo}</div>
          <DataTable
            caption={textos.que}
            data={lista.data ?? []}
            columns={[...columnas, columnaAcciones]}
            getRowId={getId}
            loading={lista.cargando && !lista.data}
            pageSize={(lista.data?.length ?? 0) > 10 ? 10 : undefined}
            emptyTitle={textos.vacioTitulo}
            emptyDescription={textos.vacioDescripcion}
          />
        </>
      )}

      <Modal
        open={edicion !== null}
        onOpenChange={(open) => !open && !guardando && setEdicion(null)}
        title={edicion?.modo === 'editar' ? textos.editar : textos.nuevo}
        size="lg"
        footer={
          <>
            <Button variant="ghost" onClick={() => setEdicion(null)} disabled={guardando}>
              Cancelar
            </Button>
            <Button type="submit" form={formId} loading={guardando}>
              {edicion?.modo === 'editar' ? 'Guardar cambios' : textos.nuevo}
            </Button>
          </>
        }
      >
        {edicion && (
          <form id={formId} onSubmit={guardar} noValidate className="flex flex-col gap-4">
            {errorGeneral && (
              <Notification tone="danger" title="No se pudo guardar">
                {errorGeneral}
              </Notification>
            )}
            <Campos valor={edicion.valor} cambiar={cambiar} errores={errores} modo={edicion.modo} />
          </form>
        )}
      </Modal>

      <ConfirmDialog
        open={porEliminar !== null}
        onOpenChange={(open) => !open && !eliminando && setPorEliminar(null)}
        tone="danger"
        title={`¿${textos.eliminar}?`}
        description={
          porEliminar && (
            <>
              Se eliminará «{describir(porEliminar)}». Esta acción no se puede deshacer.
            </>
          )
        }
        confirmLabel={textos.eliminar}
        loading={eliminando}
        onConfirm={eliminar}
      />
    </div>
  )
}
