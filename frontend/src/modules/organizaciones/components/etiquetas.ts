import type { BadgeProps } from '@/components/ui/badge'
import type {
  EstadoCampana,
  EstadoNecesidad,
  EstadoPublicacion,
  Prioridad,
  TipoCampana,
  TipoCanalDonacion,
} from '../types/organizaciones.types'

/*
 * Textos y tonos visuales de los valores del contrato.
 * Las claves son los valores EXACTOS que devuelve el backend (ContractValues.cs).
 */

type Tono = NonNullable<BadgeProps['tone']>

interface Etiqueta {
  label: string
  tone: Tono
}

export const ESTADO_PUBLICACION: Record<EstadoPublicacion, Etiqueta> = {
  borrador: { label: 'Borrador', tone: 'neutral' },
  publicada: { label: 'Publicada', tone: 'leaf' },
}

export const TIPO_CAMPANA: Record<TipoCampana, Etiqueta> = {
  concientizacion: { label: 'Concientización', tone: 'info' },
  recoleccion: { label: 'Recolección de recursos', tone: 'sand' },
}

export const ESTADO_CAMPANA: Record<EstadoCampana, Etiqueta> = {
  borrador: { label: 'Borrador', tone: 'neutral' },
  activa: { label: 'Activa', tone: 'leaf' },
  finalizada: { label: 'Finalizada', tone: 'outline' },
}

export const TIPO_CANAL: Record<TipoCanalDonacion, Etiqueta> = {
  cuenta: { label: 'Cuenta bancaria', tone: 'neutral' },
  enlace: { label: 'Enlace', tone: 'info' },
  qr: { label: 'Código QR', tone: 'sand' },
}

export const PRIORIDAD: Record<Prioridad, Etiqueta> = {
  alta: { label: 'Prioridad alta', tone: 'danger' },
  media: { label: 'Prioridad media', tone: 'warning' },
  baja: { label: 'Prioridad baja', tone: 'neutral' },
}

export const ESTADO_NECESIDAD: Record<EstadoNecesidad, Etiqueta> = {
  abierta: { label: 'Abierta', tone: 'warning' },
  cubierta: { label: 'Cubierta', tone: 'leaf' },
}

/** Opciones para un <Select> a partir de un mapa de etiquetas. */
export function opciones<K extends string>(mapa: Record<K, Etiqueta>) {
  return (Object.keys(mapa) as K[]).map((value) => ({ value, label: mapa[value].label }))
}

/** Busca la etiqueta; si el backend envía un valor nuevo, lo muestra tal cual. */
export function etiqueta<K extends string>(mapa: Record<K, Etiqueta>, valor: string): Etiqueta {
  return (mapa as Record<string, Etiqueta>)[valor] ?? { label: valor, tone: 'outline' }
}

const formatoFecha = new Intl.DateTimeFormat('es-BO', { dateStyle: 'medium' })

/**
 * Formatea una fecha de la API.
 * - DateOnly ('2026-03-15'): se arma en hora local para que no se corra un día
 *   (new Date('2026-03-15') la interpreta en UTC, que en Bolivia es el día anterior).
 * - DateTime ISO completo: se usa tal cual.
 */
export function formatearFecha(valor: string | null | undefined): string {
  if (!valor) return '—'
  const soloFecha = /^(\d{4})-(\d{2})-(\d{2})$/.exec(valor)
  const fecha = soloFecha
    ? new Date(Number(soloFecha[1]), Number(soloFecha[2]) - 1, Number(soloFecha[3]))
    : new Date(valor)
  return Number.isNaN(fecha.getTime()) ? valor : formatoFecha.format(fecha)
}
