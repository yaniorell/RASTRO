import { Link } from 'react-router-dom'
import { ArrowRight, Mail, MapPin } from 'lucide-react'
import { Avatar } from '@/components/ui/avatar'
import { Card, CardContent } from '@/components/ui/card'
import type { Organizacion } from '@/types/domain'

interface OrganizacionCardProps {
  organizacion: Organizacion
  /** Ruta al detalle. */
  to: string
}

/** Tarjeta de una organización aliada en el directorio. Toda la tarjeta es un enlace. */
export function OrganizacionCard({ organizacion, to }: OrganizacionCardProps) {
  const { nombre, descripcion, direccion, correo, logoUrl } = organizacion
  return (
    <Card interactive className="h-full">
      <CardContent className="flex h-full flex-col gap-4">
        <div className="flex items-center gap-3">
          <Avatar name={nombre} src={logoUrl ?? undefined} size="lg" />
          <h2 className="min-w-0 font-display text-lg leading-snug font-bold">
            {/* El ::after extiende el enlace a toda la tarjeta (un solo punto de foco). */}
            <Link to={to} className="after:absolute after:inset-0 after:rounded-lg">
              {nombre}
            </Link>
          </h2>
        </div>

        {descripcion && (
          <p className="line-clamp-3 text-sm text-muted-foreground">{descripcion}</p>
        )}

        <dl className="mt-auto flex flex-col gap-1.5 text-[0.8125rem] text-muted-foreground">
          {direccion && (
            <div className="flex items-center gap-2">
              <dt className="sr-only">Dirección</dt>
              <MapPin className="size-3.5 shrink-0" aria-hidden="true" />
              <dd className="truncate">{direccion}</dd>
            </div>
          )}
          <div className="flex items-center gap-2">
            <dt className="sr-only">Correo</dt>
            <Mail className="size-3.5 shrink-0" aria-hidden="true" />
            <dd className="truncate">{correo}</dd>
          </div>
        </dl>

        <span className="inline-flex items-center gap-1.5 font-display text-sm font-semibold text-primary">
          Ver perfil <ArrowRight className="size-4" aria-hidden="true" />
        </span>
      </CardContent>
    </Card>
  )
}
