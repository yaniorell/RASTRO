import { useId } from 'react'
import { Badge } from '@/components/ui/badge'
import { Checkbox } from '@/components/ui/checkbox'
import type { DataTableColumn } from '@/components/ui/data-table'
import { Field } from '@/components/ui/field'
import { Label } from '@/components/ui/label'
import { Textarea } from '@/components/ui/textarea'
import { organizacionesService } from '../../services/organizaciones.service'
import type { CanalDonacion, CanalDonacionInput } from '../../types/organizaciones.types'
import { TIPO_CANAL, etiqueta, opciones } from '../etiquetas'
import { CampoSelect } from './campos'
import { GestionRecurso, type CamposProps, type GestionProps } from './gestion-recurso'
import { limpiar, validarTexto } from './validacion'

const columnas: DataTableColumn<CanalDonacion>[] = [
  {
    id: 'detalle',
    header: 'Detalle',
    cell: (c) => <span className="line-clamp-2 break-all">{c.detalle}</span>,
    sortValue: (c) => c.detalle,
  },
  {
    id: 'tipo',
    header: 'Tipo',
    cell: (c) => {
      const e = etiqueta(TIPO_CANAL, c.tipo)
      return <Badge size="sm" tone={e.tone}>{e.label}</Badge>
    },
    sortValue: (c) => c.tipo,
  },
  {
    id: 'activo',
    header: 'Visible',
    cell: (c) =>
      c.activo ? (
        <Badge size="sm" tone="leaf" dot>Activo</Badge>
      ) : (
        <Badge size="sm" tone="outline">Inactivo</Badge>
      ),
    sortValue: (c) => (c.activo ? 0 : 1),
  },
]

const AYUDA_DETALLE: Record<string, string> = {
  cuenta: 'Banco, número de cuenta y titular.',
  enlace: 'Enlace oficial de donación (https://…).',
  qr: 'Enlace a la imagen del código QR oficial (https://…).',
}

function Campos({ valor, cambiar, errores }: CamposProps<CanalDonacionInput>) {
  const activoId = useId()
  return (
    <>
      <CampoSelect
        label="Tipo"
        required
        value={valor.tipo}
        onChange={(tipo) => cambiar({ tipo })}
        opciones={opciones(TIPO_CANAL)}
        error={errores.tipo}
      />
      <Field
        label="Detalle"
        required
        error={errores.detalle}
        hint={`${AYUDA_DETALLE[valor.tipo] ?? ''} Entre 3 y 500 caracteres.`}
      >
        <Textarea
          rows={3}
          value={valor.detalle}
          onChange={(e) => cambiar({ detalle: e.target.value })}
          maxLength={500}
        />
      </Field>
      <div className="flex items-center gap-2.5">
        <Checkbox
          id={activoId}
          checked={valor.activo ?? true}
          onCheckedChange={(v) => cambiar({ activo: v === true })}
        />
        <Label htmlFor={activoId}>Mostrar en el perfil público</Label>
      </div>
      <p className="text-[0.8125rem] text-muted-foreground">
        RASTRO solo muestra el canal: las donaciones van directo a la organización.
      </p>
    </>
  )
}

export function CanalesGestion({ idOrganizacion, onNoAutorizado }: GestionProps) {
  return (
    <GestionRecurso<CanalDonacion, CanalDonacionInput>
      idOrganizacion={idOrganizacion}
      onNoAutorizado={onNoAutorizado}
      recurso={organizacionesService.gestion.canalesDonacion}
      getId={(c) => c.idCanal}
      columnas={columnas}
      describir={(c) => `${etiqueta(TIPO_CANAL, c.tipo).label}: ${c.detalle}`}
      vacio={() => ({ tipo: 'cuenta', detalle: '', activo: true })}
      aInput={(c) => ({ tipo: c.tipo, detalle: c.detalle, activo: c.activo })}
      validar={(v) =>
        limpiar({
          tipo: v.tipo ? undefined : 'El tipo es obligatorio.',
          detalle: validarTexto(v.detalle, { nombre: 'El detalle', min: 3, max: 500 }),
        })
      }
      preparar={(v) => ({ tipo: v.tipo, detalle: v.detalle.trim(), activo: v.activo })}
      Campos={Campos}
      textos={{
        que: 'los canales de donación',
        nuevo: 'Nuevo canal',
        editar: 'Editar canal',
        eliminar: 'Eliminar canal',
        creado: 'Canal de donación creado',
        actualizado: 'Canal de donación actualizado',
        eliminado: 'Canal de donación eliminado',
        vacioTitulo: 'Todavía no hay canales de donación',
        vacioDescripcion: 'Agrega la cuenta, el enlace o el QR oficial por donde tu organización recibe apoyo.',
      }}
    />
  )
}
