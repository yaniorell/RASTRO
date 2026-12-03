import { RotateCw } from 'lucide-react'
import { Button } from '@/components/ui/button'
import { Notification } from '@/components/ui/notification'
import { esErrorDeAcceso, mensajeDeError } from '../services/api-errors'

interface ErrorAvisoProps {
  error: unknown
  /** Qué se intentaba cargar, p. ej. «los animales». */
  que: string
  onReintentar?: () => void
  className?: string
}

/** Muestra el mensaje del ProblemDetails de la API con opción de reintento. */
export function ErrorAviso({ error, que, onReintentar, className }: ErrorAvisoProps) {
  const acceso = esErrorDeAcceso(error)
  return (
    <Notification
      tone={acceso ? 'warning' : 'danger'}
      title={acceso ? `No tienes acceso a ${que}` : `No se pudieron cargar ${que}`}
      className={className}
      action={
        onReintentar && (
          <Button size="sm" variant="outline" onClick={onReintentar}>
            <RotateCw aria-hidden="true" /> Reintentar
          </Button>
        )
      }
    >
      {mensajeDeError(error)}
    </Notification>
  )
}
