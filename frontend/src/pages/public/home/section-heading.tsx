import type { ReactNode } from 'react'
import { cn } from '@/utils/cn'

interface SectionHeadingProps {
  id: string
  title: string
  intro?: ReactNode
  /** Elemento a la derecha (badge, enlace). */
  aside?: ReactNode
  className?: string
}

/** Encabezado editorial de sección: título grande alineado a la izquierda y texto breve. */
export function SectionHeading({ id, title, intro, aside, className }: SectionHeadingProps) {
  return (
    <div
      className={cn(
        'flex flex-col gap-4 md:flex-row md:items-end md:justify-between md:gap-10',
        className,
      )}
    >
      <div className="max-w-2xl">
        <h2 id={id} className="font-display text-[2rem] leading-[1.1] font-extrabold tracking-[-0.03em] text-primary sm:text-h1">
          {title}
        </h2>
        {intro && <p className="mt-4 text-lg leading-relaxed text-muted-foreground">{intro}</p>}
      </div>
      {aside && <div className="shrink-0">{aside}</div>}
    </div>
  )
}
