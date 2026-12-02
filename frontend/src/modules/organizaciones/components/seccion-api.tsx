import type { ReactNode } from 'react'
import { EmptyState } from '@/components/ui/empty-state'
import { Skeleton } from '@/components/ui/skeleton'
import { ErrorAviso } from './error-aviso'

interface SeccionApiProps<T> {
  data: T[] | undefined
  error: unknown
  cargando: boolean
  recargar: () => void
  /** Qué se carga, para los mensajes: «las campañas». */
  que: string
  vacioTitulo: string
  vacioDescripcion?: string
  /** Cuántos bloques de carga mostrar. */
  esqueletos?: number
  children: (items: T[]) => ReactNode
}

/** Resuelve los estados cargando / error / vacío de una lista y pinta el resto. */
export function SeccionApi<T>({
  data,
  error,
  cargando,
  recargar,
  que,
  vacioTitulo,
  vacioDescripcion,
  esqueletos = 2,
  children,
}: SeccionApiProps<T>) {
  if (error) return <ErrorAviso error={error} que={que} onReintentar={recargar} />
  if (cargando && !data) {
    return (
      <div className="flex flex-col gap-3" aria-busy="true" aria-label={`Cargando ${que}`}>
        {Array.from({ length: esqueletos }, (_, i) => (
          <Skeleton key={i} className="h-24 rounded-md" />
        ))}
      </div>
    )
  }
  if (!data || data.length === 0) {
    return (
      <EmptyState
        title={vacioTitulo}
        description={vacioDescripcion}
        className="rounded-md bg-surface-sunken py-8"
      />
    )
  }
  return <>{children(data)}</>
}
