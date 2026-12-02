import { FlaskConical } from 'lucide-react'
import { Badge } from '@/components/ui/badge'
import { Tooltip } from '@/components/ui/tooltip'

/**
 * Marca obligatoria para cualquier dato ficticio de demostración.
 * Regla del proyecto: ningún dato de ejemplo se presenta como real.
 */
export function SampleDataBadge({ className }: { className?: string }) {
  return (
    <Tooltip content="Cifras inventadas para la demostración. Se reemplazarán por datos de la API.">
      <button type="button" className="rounded-[10px_3px_10px_3px]">
        <Badge tone="sand" size="sm" className={className}>
          <FlaskConical className="size-3" aria-hidden="true" />
          Datos de ejemplo
        </Badge>
      </button>
    </Tooltip>
  )
}
