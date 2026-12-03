import type { BadgeProps } from '@/components/ui/badge'
import type {
  Animal,
  EstadoGeneralAnimal,
  SexoAnimal,
  TipoEventoAnimal,
} from '../types/animales.types'

type Tono = NonNullable<BadgeProps['tone']>

export interface Etiqueta {
  label: string
  tone: Tono
}

export const SEXO_ANIMAL: Record<SexoAnimal, Etiqueta> = {
  macho: { label: 'Macho', tone: 'info' },
  hembra: { label: 'Hembra', tone: 'sand' },
  desconocido: { label: 'Desconocido', tone: 'neutral' },
}

export const ESTADO_ANIMAL: Record<EstadoGeneralAnimal, Etiqueta> = {
  bajo_gestion: { label: 'Bajo gestión', tone: 'info' },
  en_rehabilitacion: { label: 'En rehabilitación', tone: 'warning' },
  liberado: { label: 'Liberado', tone: 'leaf' },
  trasladado: { label: 'Trasladado', tone: 'sand' },
  permanente: { label: 'Permanente', tone: 'neutral' },
  fallecido: { label: 'Fallecido', tone: 'danger' },
}

export const TIPO_EVENTO_ANIMAL: Record<TipoEventoAnimal, Etiqueta> = {
  status_change: { label: 'Cambio de estado', tone: 'forest' },
  general_event: { label: 'Evento general', tone: 'neutral' },
}

/** Opciones para un <Select> a partir de un mapa tipado de etiquetas. */
export function opciones<K extends string>(mapa: Record<K, Etiqueta>) {
  return (Object.keys(mapa) as K[]).map((value) => ({ value, label: mapa[value].label }))
}

/** Obtiene etiqueta y tono; si llega un valor no mapeado, lo muestra tal cual. */
export function etiqueta<K extends string>(mapa: Record<K, Etiqueta>, valor: string): Etiqueta {
  return (mapa as Record<string, Etiqueta>)[valor] ?? { label: valor, tone: 'outline' }
}

const formatoFecha = new Intl.DateTimeFormat('es-BO', { dateStyle: 'medium' })
const formatoFechaHora = new Intl.DateTimeFormat('es-BO', {
  dateStyle: 'medium',
  timeStyle: 'short',
})

/**
 * Formatea DateOnly ('YYYY-MM-DD') en hora local para evitar desfase de día en UTC-4.
 */
export function formatearFecha(valor: string | null | undefined): string {
  if (!valor) return '—'
  const soloFecha = /^(\d{4})-(\d{2})-(\d{2})$/.exec(valor)
  const fecha = soloFecha
    ? new Date(Number(soloFecha[1]), Number(soloFecha[2]) - 1, Number(soloFecha[3]))
    : new Date(valor)
  return Number.isNaN(fecha.getTime()) ? valor : formatoFecha.format(fecha)
}

export function formatearFechaHora(valor: string | null | undefined): string {
  if (!valor) return '—'
  const fecha = new Date(valor)
  return Number.isNaN(fecha.getTime()) ? valor : formatoFechaHora.format(fecha)
}

export function normalizarOpcional(valor: string | null | undefined): string | null {
  if (!valor) return null
  const limpio = valor.trim()
  return limpio.length > 0 ? limpio : null
}

export function nombreVisibleAnimal(
  animal: Pick<Animal, 'nombre' | 'codigoInterno' | 'idAnimal'>,
): string {
  return animal.nombre?.trim() || animal.codigoInterno?.trim() || `Animal #${animal.idAnimal}`
}
