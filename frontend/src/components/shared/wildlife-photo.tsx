import { ImageOff } from 'lucide-react'
import { cn } from '@/utils/cn'
import { PHOTOS, photoUrl, type PhotoKey } from '@/assets/images/photos'
import { PawPrint } from './paw-print'
import { TopoPattern } from './topo-pattern'

interface WildlifePhotoProps {
  photo: PhotoKey
  className?: string
  /** Muestra el crédito sobre la imagen (abajo a la derecha). */
  showCredit?: boolean
  /** true para la imagen principal (carga prioritaria). */
  priority?: boolean
}

/**
 * Fotografía de fauna con respaldo ilustrado. Si el archivo aún no existe en
 * src/assets/images/, se ve un placeholder marcado como tal (nunca una imagen rota).
 */
export function WildlifePhoto({ photo, className, showCredit = false, priority }: WildlifePhotoProps) {
  const info = PHOTOS[photo]
  const url = photoUrl(photo)

  if (!url) {
    return (
      <div
        role="img"
        aria-label={`Espacio reservado para una fotografía: ${info.subject}`}
        className={cn(
          'relative isolate overflow-hidden bg-linear-150 from-salvia-300 via-salvia-500 to-bosque-700',
          className,
        )}
      >
        <TopoPattern
          seed={photo.length * 0.7}
          rings={11}
          className="absolute inset-0 size-full text-marfil-100 opacity-25"
        />
        <PawPrint className="absolute -right-6 -bottom-8 size-48 rotate-[-18deg] text-bosque-900/25" />
        <span className="absolute bottom-3 left-3 inline-flex items-center gap-1.5 rounded-[10px_3px_10px_3px] bg-surface/90 px-2.5 py-1.5 text-xs font-medium text-foreground">
          <ImageOff className="size-3.5 text-muted-foreground" aria-hidden="true" />
          Foto pendiente: {info.subject}
        </span>
      </div>
    )
  }

  return (
    <figure className={cn('relative overflow-hidden', className)}>
      <img
        src={url}
        alt={info.alt}
        loading={priority ? 'eager' : 'lazy'}
        fetchPriority={priority ? 'high' : undefined}
        decoding="async"
        className="size-full object-cover"
      />
      {showCredit && info.credit && (
        <figcaption className="absolute right-2 bottom-2 rounded-xs bg-carbon-900/60 px-2 py-1 text-[0.6875rem] text-marfil-100">
          Foto: {info.credit}
        </figcaption>
      )}
    </figure>
  )
}
