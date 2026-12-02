import { Trees } from 'lucide-react'
import { PlaceholderPage } from '@/components/shared/placeholder-page'

/* PLACEHOLDER: reemplazar por la pantalla real del módulo. */
export default function RehabilitacionPage() {
  return (
    <PlaceholderPage
      title="Rehabilitación"
      description="Sigue la rehabilitación de cada animal hasta su liberación o destino final."
      icon={Trees}
      owner="Integrante del módulo 5"
      planned={[
        'Etapas de rehabilitación',
        'Liberaciones',
        'Traslados entre organizaciones',
        'Destinos finales',
        'Roles y permisos de usuarios',
        'Integración general y dashboard',
      ]}
    />
  )
}
