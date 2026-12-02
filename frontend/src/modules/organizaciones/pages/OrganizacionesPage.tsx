import { Building2 } from 'lucide-react'
import { PlaceholderPage } from '@/components/shared/placeholder-page'

/* PLACEHOLDER: reemplazar por la pantalla real del módulo. */
export default function OrganizacionesPage() {
  return (
    <PlaceholderPage
      title="Organizaciones"
      description="Gestiona el perfil de tu organización y el contenido que se muestra en el sitio público."
      icon={Building2}
      owner="Integrante del módulo 1"
      planned={[
        'Registro y perfil de organizaciones',
        'Revisión: pendiente, aprobada o rechazada',
        'Publicaciones y novedades',
        'Campañas de concientización y recolección',
        'Canales oficiales de donación',
        'Necesidades del refugio',
      ]}
    />
  )
}
