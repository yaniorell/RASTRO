import type { ReactNode } from 'react'
import { cn } from '@/utils/cn'
import { Breadcrumb, type BreadcrumbItem } from '@/components/ui/breadcrumb'

interface PageHeaderProps {
  title: string
  description?: string
  breadcrumbs?: BreadcrumbItem[]
  /** Botones a la derecha (acción principal de la página). */
  actions?: ReactNode
  /** Elementos junto al título (p. ej. <SampleDataBadge/>). */
  meta?: ReactNode
  className?: string
}

/** Cabecera estándar de cada página del panel de gestión. */
export function PageHeader({
  title,
  description,
  breadcrumbs,
  actions,
  meta,
  className,
}: PageHeaderProps) {
  return (
    <header className={cn('mb-8 flex flex-col gap-4', className)}>
      {breadcrumbs && <Breadcrumb items={breadcrumbs} />}
      <div className="flex flex-col gap-4 sm:flex-row sm:items-end sm:justify-between">
        <div className="min-w-0">
          <div className="flex flex-wrap items-center gap-3">
            <h1 className="font-display text-[1.75rem] leading-tight font-extrabold tracking-[-0.025em] sm:text-h2">
              {title}
            </h1>
            {meta}
          </div>
          {description && (
            <p className="mt-2 max-w-2xl text-[0.9375rem] text-muted-foreground">{description}</p>
          )}
        </div>
        {actions && <div className="flex shrink-0 flex-wrap gap-2">{actions}</div>}
      </div>
    </header>
  )
}
