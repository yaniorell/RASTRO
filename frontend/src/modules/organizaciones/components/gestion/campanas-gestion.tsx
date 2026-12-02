import { Badge } from '@/components/ui/badge'
import type { DataTableColumn } from '@/components/ui/data-table'
import { Field } from '@/components/ui/field'
import { Input } from '@/components/ui/input'
import { Textarea } from '@/components/ui/textarea'
import { organizacionesService } from '../../services/organizaciones.service'
import type { Campana, CampanaInput } from '../../types/organizaciones.types'
import { ESTADO_CAMPANA, TIPO_CAMPANA, etiqueta, formatearFecha, opciones } from '../etiquetas'
import { CampoSelect } from './campos'
import { GestionRecurso, type CamposProps, type GestionProps } from './gestion-recurso'
import { limpiar, validarTexto } from './validacion'

const columnas: DataTableColumn<Campana>[] = [
  {
    id: 'titulo',
    header: 'Título',
    cell: (c) => <span className="font-medium">{c.titulo}</span>,
    sortValue: (c) => c.titulo,
  },
  {
    id: 'tipo',
    header: 'Tipo',
    cell: (c) => {
      const e = etiqueta(TIPO_CAMPANA, c.tipo)
      return <Badge size="sm" tone={e.tone}>{e.label}</Badge>
    },
    sortValue: (c) => c.tipo,
  },
  {
    id: 'estado',
    header: 'Estado',
    cell: (c) => {
      const e = etiqueta(ESTADO_CAMPANA, c.estado)
      return <Badge size="sm" tone={e.tone}>{e.label}</Badge>
    },
    sortValue: (c) => c.estado,
  },
  {
    id: 'fechas',
    header: 'Vigencia',
    cell: (c) => (
      <span className="text-muted-foreground tabular">
        {formatearFecha(c.fechaInicio)} – {c.fechaFin ? formatearFecha(c.fechaFin) : 'sin fin'}
      </span>
    ),
    // 'YYYY-MM-DD' se ordena bien como texto.
    sortValue: (c) => c.fechaInicio,
  },
]

function Campos({ valor, cambiar, errores }: CamposProps<CampanaInput>) {
  return (
    <>
      <Field label="Título" required error={errores.titulo}>
        <Input value={valor.titulo} onChange={(e) => cambiar({ titulo: e.target.value })} maxLength={200} />
      </Field>
      <Field label="Descripción" required error={errores.descripcion} hint="Entre 3 y 4000 caracteres.">
        <Textarea
          rows={5}
          value={valor.descripcion}
          onChange={(e) => cambiar({ descripcion: e.target.value })}
          maxLength={4000}
        />
      </Field>
      <div className="grid gap-4 sm:grid-cols-2">
        <CampoSelect
          label="Tipo"
          required
          value={valor.tipo}
          onChange={(tipo) => cambiar({ tipo })}
          opciones={opciones(TIPO_CAMPANA)}
          error={errores.tipo}
        />
        <CampoSelect
          label="Estado"
          value={valor.estado}
          onChange={(estado) => cambiar({ estado })}
          opciones={opciones(ESTADO_CAMPANA)}
          error={errores.estado}
          hint="Solo las activas se ven en el perfil público."
        />
        <Field label="Fecha de inicio" required error={errores.fechaInicio}>
          <Input
            type="date"
            value={valor.fechaInicio}
            onChange={(e) => cambiar({ fechaInicio: e.target.value })}
          />
        </Field>
        <Field label="Fecha de fin" error={errores.fechaFin} hint="Opcional.">
          <Input
            type="date"
            value={valor.fechaFin ?? ''}
            min={valor.fechaInicio || undefined}
            onChange={(e) => cambiar({ fechaFin: e.target.value })}
          />
        </Field>
      </div>
    </>
  )
}

export function CampanasGestion({ idOrganizacion, onNoAutorizado }: GestionProps) {
  return (
    <GestionRecurso<Campana, CampanaInput>
      idOrganizacion={idOrganizacion}
      onNoAutorizado={onNoAutorizado}
      recurso={organizacionesService.gestion.campanas}
      getId={(c) => c.idCampana}
      columnas={columnas}
      describir={(c) => c.titulo}
      vacio={() => ({
        titulo: '',
        descripcion: '',
        tipo: 'concientizacion',
        fechaInicio: '',
        fechaFin: '',
        estado: 'borrador',
      })}
      aInput={(c) => ({
        titulo: c.titulo,
        descripcion: c.descripcion,
        tipo: c.tipo,
        fechaInicio: c.fechaInicio,
        fechaFin: c.fechaFin ?? '',
        estado: c.estado,
      })}
      validar={(v) =>
        limpiar({
          titulo: validarTexto(v.titulo, { nombre: 'El título', min: 3, max: 200 }),
          descripcion: validarTexto(v.descripcion, { nombre: 'La descripción', femenino: true, min: 3, max: 4000 }),
          tipo: v.tipo ? undefined : 'El tipo es obligatorio.',
          fechaInicio: v.fechaInicio ? undefined : 'La fecha de inicio es obligatoria.',
          // Las fechas 'YYYY-MM-DD' se comparan bien como texto.
          fechaFin:
            v.fechaFin && v.fechaInicio && v.fechaFin < v.fechaInicio
              ? 'La fecha de fin no puede ser anterior a la fecha de inicio.'
              : undefined,
        })
      }
      preparar={(v) => ({
        titulo: v.titulo.trim(),
        descripcion: v.descripcion.trim(),
        tipo: v.tipo,
        fechaInicio: v.fechaInicio,
        fechaFin: v.fechaFin || null,
        estado: v.estado,
      })}
      Campos={Campos}
      textos={{
        que: 'las campañas',
        nuevo: 'Nueva campaña',
        editar: 'Editar campaña',
        eliminar: 'Eliminar campaña',
        creado: 'Campaña creada',
        actualizado: 'Campaña actualizada',
        eliminado: 'Campaña eliminada',
        vacioTitulo: 'Todavía no hay campañas',
        vacioDescripcion: 'Crea campañas de concientización o de recolección de recursos.',
      }}
    />
  )
}
