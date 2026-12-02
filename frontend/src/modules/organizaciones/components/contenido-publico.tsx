import { CalendarDays, ExternalLink, Landmark, Link2, QrCode, type LucideIcon } from 'lucide-react'
import { Badge } from '@/components/ui/badge'
import { Card, CardContent } from '@/components/ui/card'
import type {
  Campana,
  CanalDonacion,
  Necesidad,
  Publicacion,
  TipoCanalDonacion,
} from '../types/organizaciones.types'
import { PRIORIDAD, TIPO_CAMPANA, TIPO_CANAL, etiqueta, formatearFecha } from './etiquetas'

/*
 * Presentación del contenido público de una organización.
 * Solo reciben datos ya cargados: la carga la hace la página.
 */

/** Solo se enlazan URLs http(s), para no ejecutar «javascript:» ni similares. */
function esUrlSegura(valor: string) {
  try {
    const url = new URL(valor)
    return url.protocol === 'https:' || url.protocol === 'http:'
  } catch {
    return false
  }
}

export function PublicacionesLista({ items }: { items: Publicacion[] }) {
  return (
    <ul className="flex flex-col gap-4">
      {items.map((p) => (
        <li key={p.idPublicacion}>
          <Card>
            <CardContent className="flex flex-col gap-3 sm:flex-row sm:gap-5">
              {p.imagen && esUrlSegura(p.imagen) && (
                <img
                  src={p.imagen}
                  alt=""
                  loading="lazy"
                  className="aspect-[4/3] w-full shrink-0 rounded-[1.25rem_0.375rem_1.25rem_0.375rem] object-cover sm:w-44"
                />
              )}
              <div className="min-w-0">
                <div className="flex flex-wrap items-center gap-2 text-[0.8125rem] text-muted-foreground">
                  <Badge size="sm" tone="outline" className="capitalize">
                    {p.tipo}
                  </Badge>
                  {p.fechaPublicacion && (
                    <time dateTime={p.fechaPublicacion}>{formatearFecha(p.fechaPublicacion)}</time>
                  )}
                </div>
                <h3 className="mt-2 font-display text-lg font-bold">{p.titulo}</h3>
                <p className="mt-1.5 max-w-2xl text-[0.9375rem] whitespace-pre-line text-foreground/85">
                  {p.contenido}
                </p>
              </div>
            </CardContent>
          </Card>
        </li>
      ))}
    </ul>
  )
}

export function CampanasLista({ items }: { items: Campana[] }) {
  return (
    <ul className="grid gap-4 md:grid-cols-2">
      {items.map((c) => {
        const tipo = etiqueta(TIPO_CAMPANA, c.tipo)
        return (
          <li key={c.idCampana}>
            <Card className="h-full">
              <CardContent className="flex h-full flex-col gap-2.5">
                <Badge size="sm" tone={tipo.tone} className="self-start">
                  {tipo.label}
                </Badge>
                <h3 className="font-display text-lg font-bold">{c.titulo}</h3>
                <p className="text-sm whitespace-pre-line text-muted-foreground">{c.descripcion}</p>
                <p className="mt-auto flex items-center gap-2 pt-2 text-[0.8125rem] text-muted-foreground">
                  <CalendarDays className="size-4" aria-hidden="true" />
                  {c.fechaFin
                    ? `Del ${formatearFecha(c.fechaInicio)} al ${formatearFecha(c.fechaFin)}`
                    : `Desde el ${formatearFecha(c.fechaInicio)}`}
                </p>
              </CardContent>
            </Card>
          </li>
        )
      })}
    </ul>
  )
}

export function NecesidadesLista({ items }: { items: Necesidad[] }) {
  // Primero las de prioridad alta.
  const orden = { alta: 0, media: 1, baja: 2 } as Record<string, number>
  const ordenadas = [...items].sort((a, b) => (orden[a.prioridad] ?? 3) - (orden[b.prioridad] ?? 3))
  return (
    <ul className="flex flex-col divide-y divide-border">
      {ordenadas.map((n) => {
        const prioridad = etiqueta(PRIORIDAD, n.prioridad)
        return (
          <li key={n.idNecesidad} className="flex flex-col gap-1.5 py-3 first:pt-0 last:pb-0">
            <Badge size="sm" tone={prioridad.tone} dot className="self-start">
              {prioridad.label}
            </Badge>
            <p className="text-sm">{n.descripcion}</p>
          </li>
        )
      })}
    </ul>
  )
}

const ICONO_CANAL: Record<TipoCanalDonacion, LucideIcon> = {
  cuenta: Landmark,
  enlace: Link2,
  qr: QrCode,
}

export function CanalesLista({ items }: { items: CanalDonacion[] }) {
  return (
    <ul className="flex flex-col gap-3">
      {items.map((c) => {
        const Icono = ICONO_CANAL[c.tipo] ?? Link2
        const enlazable = (c.tipo === 'enlace' || c.tipo === 'qr') && esUrlSegura(c.detalle)
        return (
          <li key={c.idCanal} className="flex gap-3">
            <span className="inline-flex size-9 shrink-0 items-center justify-center rounded-[10px_3px_10px_3px] bg-accent-soft text-accent-text">
              <Icono className="size-4" aria-hidden="true" />
            </span>
            <div className="min-w-0">
              <p className="text-xs text-muted-foreground">{etiqueta(TIPO_CANAL, c.tipo).label}</p>
              {enlazable ? (
                <a
                  href={c.detalle}
                  target="_blank"
                  rel="noopener noreferrer"
                  className="inline-flex items-center gap-1 text-sm font-medium break-all text-primary underline-offset-4 hover:underline"
                >
                  {c.tipo === 'qr' ? 'Ver código QR' : c.detalle}
                  <ExternalLink className="size-3.5 shrink-0" aria-hidden="true" />
                  <span className="sr-only">(se abre en otra pestaña)</span>
                </a>
              ) : (
                <p className="text-sm font-medium break-words whitespace-pre-line">{c.detalle}</p>
              )}
            </div>
          </li>
        )
      })}
    </ul>
  )
}
