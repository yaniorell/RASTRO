import type { LucideIcon } from 'lucide-react'
import { Hammer } from 'lucide-react'
import { Badge } from '@/components/ui/badge'
import { Card } from '@/components/ui/card'
import { PageHeader } from './page-header'
import { TopoPattern } from './topo-pattern'

interface PlaceholderPageProps {
  title: string
  description: string
  icon: LucideIcon
  /** Qué incluirá la pantalla cuando esté terminada. */
  planned: string[]
  owner?: string
}

/**
 * Pantalla provisional de un módulo en desarrollo. Deja claro que no es funcional
 * y lista lo que vendrá, para que nadie confunda la plantilla con el producto final.
 */
export function PlaceholderPage({ title, description, icon: Icon, planned, owner }: PlaceholderPageProps) {
  return (
    <>
      <PageHeader
        title={title}
        description={description}
        meta={
          <Badge tone="warning" dot>
            En desarrollo
          </Badge>
        }
      />
      <Card variant="sunken" className="relative overflow-hidden p-6 sm:p-10">
        <TopoPattern
          seed={1.9}
          className="absolute -top-24 -right-24 size-96 text-leaf opacity-25"
        />
        <div className="relative grid gap-8 md:grid-cols-[auto_1fr] md:items-start">
          <span className="inline-flex size-16 items-center justify-center rounded-[22px_6px_22px_6px] bg-primary text-accent">
            <Icon className="size-7" aria-hidden="true" />
          </span>
          <div>
            <h2 className="font-display text-h3 font-bold">Esta sección aún no tiene funciones</h2>
            <p className="mt-2 max-w-xl text-muted-foreground">
              La estructura, la ruta y la navegación ya están listas. Estas son las funciones
              previstas para el módulo:
            </p>
            <ul className="mt-5 grid gap-2.5 sm:grid-cols-2">
              {planned.map((p) => (
                <li key={p} className="flex items-start gap-2.5 text-[0.9375rem]">
                  <Hammer className="mt-0.5 size-4 shrink-0 text-accent-text" aria-hidden="true" />
                  {p}
                </li>
              ))}
            </ul>
            {owner && (
              <p className="mt-6 text-sm text-muted-foreground">
                Responsable: <span className="font-medium text-foreground">{owner}</span>
              </p>
            )}
          </div>
        </div>
      </Card>
    </>
  )
}
