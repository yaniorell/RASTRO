import { useState } from 'react'
import { cn } from '@/utils/cn'
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card'
import { Checkbox } from '@/components/ui/checkbox'
import { Notification } from '@/components/ui/notification'
import { alerts, initialTasks } from './demo-data'

/** Alertas activas y tareas pendientes. Marcar una tarea solo cambia el estado local (demo). */
export function TasksPanel() {
  const [tasks, setTasks] = useState(initialTasks)
  const pending = tasks.filter((t) => !t.done).length

  function toggle(id: number) {
    setTasks((ts) => ts.map((t) => (t.id === id ? { ...t, done: !t.done } : t)))
  }

  return (
    <Card className="h-full">
      <CardHeader>
        <div>
          <CardTitle>Alertas y tareas</CardTitle>
          <CardDescription aria-live="polite">
            {pending === 0 ? 'Todo al día.' : `${pending} tareas pendientes.`}
          </CardDescription>
        </div>
      </CardHeader>
      <CardContent className="flex flex-col gap-5">
        <div className="flex flex-col gap-2.5">
          {alerts.map((a) => (
            <Notification key={a.id} tone={a.tone} title={a.text} className="p-3" />
          ))}
        </div>
        <ul className="flex flex-col">
          {tasks.map((t) => {
            const id = `task-${t.id}`
            return (
              <li key={t.id} className="flex items-start gap-3 border-t border-border py-3 first:border-0">
                <Checkbox id={id} checked={t.done} onCheckedChange={() => toggle(t.id)} className="mt-0.5" />
                <label htmlFor={id} className="flex min-w-0 flex-1 cursor-pointer flex-col text-sm">
                  <span className={cn('transition-colors', t.done && 'text-muted-foreground line-through')}>
                    {t.text}
                  </span>
                  <span className="mt-0.5 text-xs text-muted-foreground">{t.due}</span>
                </label>
              </li>
            )
          })}
        </ul>
      </CardContent>
    </Card>
  )
}
