import { UsersRound } from 'lucide-react'
import { PlaceholderPage } from '@/components/shared/placeholder-page'

/* PLACEHOLDER: reemplazar por la pantalla real del módulo. */
export default function CiudadanosPage() {
  return (
    <PlaceholderPage
      title="Ciudadanos"
      description="Revisa los reportes de la ciudadanía y gestiona a las personas voluntarias."
      icon={UsersRound}
      owner="Integrante del módulo 2"
      planned={[
        'Registro y perfil de ciudadanos',
        'Reportes de animales en peligro',
        'Revisión de reportes por personal autorizado',
        'Seguimiento del estado de cada reporte',
        'Gestión de voluntarios',
      ]}
    />
  )
}
