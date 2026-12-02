import { Badge } from '@/components/ui/badge'
import type { DataTableColumn } from '@/components/ui/data-table'
import { Field } from '@/components/ui/field'
import { Input } from '@/components/ui/input'
import { Textarea } from '@/components/ui/textarea'
import { organizacionesService } from '../../services/organizaciones.service'
import type { Publicacion, PublicacionInput } from '../../types/organizaciones.types'
import { ESTADO_PUBLICACION, etiqueta, formatearFecha, opciones } from '../etiquetas'
import { CampoSelect } from './campos'
import { GestionRecurso, type CamposProps, type GestionProps } from './gestion-recurso'
import { limpiar, validarTexto } from './validacion'

const columnas: DataTableColumn<Publicacion>[] = [
  {
    id: 'titulo',
    header: 'Título',
    cell: (p) => <span className="font-medium">{p.titulo}</span>,
    sortValue: (p) => p.titulo,
  },
  {
    id: 'tipo',
    header: 'Tipo',
    cell: (p) => <span className="capitalize">{p.tipo}</span>,
    sortValue: (p) => p.tipo,
  },
  {
    id: 'estado',
    header: 'Estado',
    cell: (p) => {
      const e = etiqueta(ESTADO_PUBLICACION, p.estado)
      return <Badge size="sm" tone={e.tone}>{e.label}</Badge>
    },
    sortValue: (p) => p.estado,
  },
  {
    id: 'fecha',
    header: 'Publicada el',
    // Un borrador no tiene fecha (null).
    cell: (p) => (
      <span className="text-muted-foreground tabular">
        {p.fechaPublicacion ? formatearFecha(p.fechaPublicacion) : 'Sin publicar'}
      </span>
    ),
    sortValue: (p) => p.fechaPublicacion ?? '',
  },
]

function Campos({ valor, cambiar, errores }: CamposProps<PublicacionInput>) {
  return (
    <>
      <Field label="Título" required error={errores.titulo}>
        <Input value={valor.titulo} onChange={(e) => cambiar({ titulo: e.target.value })} maxLength={200} />
      </Field>
      <div className="grid gap-4 sm:grid-cols-2">
        <Field label="Tipo" required error={errores.tipo} hint="Ej.: noticia, rescate, evento.">
          <Input value={valor.tipo} onChange={(e) => cambiar({ tipo: e.target.value })} maxLength={30} />
        </Field>
        <CampoSelect
          label="Estado"
          value={valor.estado}
          onChange={(estado) => cambiar({ estado })}
          opciones={opciones(ESTADO_PUBLICACION)}
          error={errores.estado}
          hint="Solo las publicadas se ven en el perfil público."
        />
      </div>
      <Field label="Contenido" required error={errores.contenido} hint="Entre 3 y 4000 caracteres.">
        <Textarea
          rows={6}
          value={valor.contenido}
          onChange={(e) => cambiar({ contenido: e.target.value })}
          maxLength={4000}
        />
      </Field>
      <Field
        label="URL de la imagen"
        error={errores.imagen}
        hint="Opcional. No uses fotos sensibles (animales heridos, ubicaciones exactas)."
      >
        <Input
          type="url"
          value={valor.imagen ?? ''}
          onChange={(e) => cambiar({ imagen: e.target.value })}
          maxLength={300}
          placeholder="https://…"
        />
      </Field>
    </>
  )
}

export function PublicacionesGestion({ idOrganizacion, onNoAutorizado }: GestionProps) {
  return (
    <GestionRecurso<Publicacion, PublicacionInput>
      idOrganizacion={idOrganizacion}
      onNoAutorizado={onNoAutorizado}
      recurso={organizacionesService.gestion.publicaciones}
      getId={(p) => p.idPublicacion}
      columnas={columnas}
      describir={(p) => p.titulo}
      vacio={() => ({ titulo: '', contenido: '', tipo: 'noticia', imagen: '', estado: 'borrador' })}
      aInput={(p) => ({
        titulo: p.titulo,
        contenido: p.contenido,
        tipo: p.tipo,
        imagen: p.imagen ?? '',
        estado: p.estado,
      })}
      validar={(v) =>
        limpiar({
          titulo: validarTexto(v.titulo, { nombre: 'El título', min: 3, max: 200 }),
          contenido: validarTexto(v.contenido, { nombre: 'El contenido', min: 3, max: 4000 }),
          tipo: validarTexto(v.tipo, { nombre: 'El tipo', min: 1, max: 30 }),
          imagen:
            (v.imagen ?? '').trim().length > 300
              ? 'La imagen no puede superar los 300 caracteres.'
              : undefined,
        })
      }
      preparar={(v) => ({
        titulo: v.titulo.trim(),
        contenido: v.contenido.trim(),
        tipo: v.tipo.trim(),
        imagen: v.imagen?.trim() || null,
        estado: v.estado,
      })}
      Campos={Campos}
      textos={{
        que: 'las publicaciones',
        nuevo: 'Nueva publicación',
        editar: 'Editar publicación',
        eliminar: 'Eliminar publicación',
        creado: 'Publicación creada',
        actualizado: 'Publicación actualizada',
        eliminado: 'Publicación eliminada',
        vacioTitulo: 'Todavía no hay publicaciones',
        vacioDescripcion: 'Comparte novedades de tu organización: rescates, liberaciones o eventos.',
      }}
    />
  )
}
