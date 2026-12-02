import { Bird, HeartPulse, Megaphone, Stethoscope, Trees, type LucideIcon } from 'lucide-react'
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card'
import { recentActivity } from './demo-data'

const kindIcon: Record<(typeof recentActivity)[number]['kind'], LucideIcon> = {
  vet: Stethoscope,
  ingreso: Bird,
  cuidado: HeartPulse,
  publicacion: Megaphone,
  liberacion: Trees,
}

/** Línea de tiempo de la actividad reciente del equipo. */
export function RecentActivity() {
  return (
    <Card className="h-full">
      <CardHeader>
        <CardTitle>Actividad reciente</CardTitle>
      </CardHeader>
      <CardContent>
        <ol className="relative space-y-5 before:absolute before:top-2 before:bottom-2 before:left-[15px] before:w-px before:bg-border">
          {recentActivity.map((a) => {
            const Icon = kindIcon[a.kind]
            return (
              <li key={a.id} className="relative flex gap-3.5">
                <span className="relative z-10 inline-flex size-8 shrink-0 items-center justify-center rounded-full border border-border bg-surface text-leaf-text">
                  <Icon className="size-4" aria-hidden="true" />
                </span>
                <div className="min-w-0 pt-0.5 text-sm leading-snug">
                  <p>
                    <span className="font-medium">{a.who}</span> {a.what}{' '}
                    <span className="font-medium text-primary">{a.target}</span>
                  </p>
                  <p className="mt-1 text-xs text-muted-foreground">{a.when}</p>
                </div>
              </li>
            )
          })}
        </ol>
      </CardContent>
    </Card>
  )
}
