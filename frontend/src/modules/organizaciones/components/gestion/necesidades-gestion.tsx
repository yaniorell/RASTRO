import { Badge } from '@/components/ui/badge'
import type { DataTableColumn } from '@/components/ui/data-table'
import { Field } from '@/components/ui/field'
import { Textarea } from '@/components/ui/textarea'
import { organizacionesService } from '../../services/organizaciones.service'
import type { Necesidad, NecesidadInput } from '../../types/organizaciones.types'
import { ESTADO_NECESIDAD, PRIORIDAD, etiqueta, opciones } from '../etiquetas'
import { CampoSelect } from './campos'
import { GestionRecurso, type CamposProps, type GestionProps } from './gestion-recurso'
import { limpiar, validarTexto } from './validacion'

const columnas: DataTableColumn<Necesidad>[] = [
  {
    id: 'descripcion',
    header: 'Descripción',
    cell: (n) => <span className="line-clamp-2">{n.descripcion}</span>,
    sortValue: (n) => n.descripcion,
  },
  {
    id: 'prioridad',
    header: 'Prioridad',
    cell: (n) => {
      const e = etiqueta(PRIORIDAD, n.prioridad)
      return <Badge size="sm" tone={e.tone} dot>{e.label.replace('Prioridad ', '')}</Badge>
    },
    sortValue: (n) => ({ alta: 0, media: 1, baja: 2 })[n.prioridad] ?? 3,
  },
  {
    id: 'estado',
    header: 'Estado',
    cell: (n) => {
      const e = etiqueta(ESTADO_NECESIDAD, n.estado)
      return <Badge size="sm" tone={e.tone}>{e.label}</Badge>
    },
    sortValue: (n) => n.estado,
  },
]

function Campos({ valor, cambiar, errores, modo }: CamposProps<NecesidadInput>) {
  return (
    <>
      <Field label="Descripción" required error={errores.descripcion} hint="Entre 3 y 500 caracteres.">
        <Textarea
          value={valor.descripcion}
          onChange={(e) => cambiar({ descripcion: e.target.value })}
          maxLength={500}
          placeholder="Ej.: Frutas frescas para los monos aulladores"
        />
      </Field>
      <div className="grid gap-4 sm:grid-cols-2">
        <CampoSelect
          label="Prioridad"
          required
          value={valor.prioridad}
          onChange={(prioridad) => cambiar({ prioridad })}
          opciones={opciones(PRIORIDAD)}
          error={errores.prioridad}
        />
        {/* Al crear, la API siempre la deja «abierta»: el estado solo se edita. */}
        {modo === 'editar' && (
          <CampoSelect
            label="Estado"
            value={valor.estado}
            onChange={(estado) => cambiar({ estado })}
            opciones={opciones(ESTADO_NECESIDAD)}
            error={errores.estado}
          />
        )}
      </div>
    </>
  )
}

export function NecesidadesGestion({ idOrganizacion, onNoAutorizado }: GestionProps) {
  return (
    <GestionRecurso<Necesidad, NecesidadInput>
      idOrganizacion={idOrganizacion}
      onNoAutorizado={onNoAutorizado}
      recurso={organizacionesService.gestion.necesidades}
      getId={(n) => n.idNecesidad}
      columnas={columnas}
      describir={(n) => n.descripcion}
      vacio={() => ({ descripcion: '', prioridad: 'media' })}
      aInput={(n) => ({ descripcion: n.descripcion, prioridad: n.prioridad, estado: n.estado })}
      validar={(v) =>
        limpiar({
          descripcion: validarTexto(v.descripcion, { nombre: 'La descripción', femenino: true, min: 3, max: 500 }),
          prioridad: v.prioridad ? undefined : 'La prioridad es obligatoria.',
        })
      }
      preparar={(v, modo) => ({
        descripcion: v.descripcion.trim(),
        prioridad: v.prioridad,
        ...(modo === 'editar' && { estado: v.estado }),
      })}
      Campos={Campos}
      textos={{
        que: 'las necesidades',
        nuevo: 'Nueva necesidad',
        editar: 'Editar necesidad',
        eliminar: 'Eliminar necesidad',
        creado: 'Necesidad creada',
        actualizado: 'Necesidad actualizada',
        eliminado: 'Necesidad eliminada',
        vacioTitulo: 'Todavía no registraste necesidades',
        vacioDescripcion: 'Publica lo que tu organización necesita para que la ciudadanía pueda ayudar.',
      }}
    />
  )
}
