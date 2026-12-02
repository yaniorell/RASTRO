import { Link } from 'react-router-dom'
import { ClipboardCheck, Megaphone, PawPrint as PawIcon, Stethoscope, type LucideIcon } from 'lucide-react'
import { cn } from '@/utils/cn'
import { modules } from '@/routes/moduleRegistry'

interface QuickAction {
  label: string
  description: string
  icon: LucideIcon
  /** id del módulo que resuelve la acción (carpeta en src/modules). */
  moduleId: string
}

const actions: QuickAction[] = [
  { label: 'Registrar ingreso', description: 'Nuevo animal rescatado', icon: PawIcon, moduleId: 'animales' },
  { label: 'Revisar reportes', description: 'Avisos de la ciudadanía', icon: ClipboardCheck, moduleId: 'ciudadanos' },
  { label: 'Programar control', description: 'Atención veterinaria', icon: Stethoscope, moduleId: 'atencion-animal' },
  { label: 'Publicar novedad', description: 'Para el sitio público', icon: Megaphone, moduleId: 'organizaciones' },
]

const tileClasses =
  'group flex h-full items-center gap-3.5 rounded-md border border-border bg-surface p-4 text-left transition-[border-color,box-shadow,transform] duration-(--duration-base)'

/**
 * Accesos rápidos. Cada uno se activa solo si su módulo está registrado;
 * si no, se muestra deshabilitado con "Módulo en desarrollo".
 */
export function QuickAccess() {
  return (
    <section aria-labelledby="quick-title">
      <h2 id="quick-title" className="mb-3 font-display text-lg font-bold">
        Accesos rápidos
      </h2>
      <ul className="grid grid-cols-1 gap-3 sm:grid-cols-2 xl:grid-cols-4">
        {actions.map((a) => {
          const mod = modules.find((m) => m.id === a.moduleId)
          const content = (
            <>
              <span className="inline-flex size-10 shrink-0 items-center justify-center rounded-[12px_4px_12px_4px] bg-muted text-primary transition-colors group-hover:bg-primary group-hover:text-accent">
                <a.icon className="size-5" aria-hidden="true" />
              </span>
              <span className="min-w-0">
                <span className="block font-display font-bold">{a.label}</span>
                <span className="block text-[0.8125rem] text-muted-foreground">
                  {mod ? a.description : 'Módulo en desarrollo'}
                </span>
              </span>
            </>
          )
          return (
            <li key={a.label}>
              {mod ? (
                <Link
                  to={mod.basePath}
                  className={cn(tileClasses, 'hover:-translate-y-0.5 hover:border-border-strong hover:shadow-md')}
                >
                  {content}
                </Link>
              ) : (
                <div className={cn(tileClasses, 'opacity-60')} aria-disabled="true">
                  {content}
                </div>
              )}
            </li>
          )
        })}
      </ul>
    </section>
  )
}
