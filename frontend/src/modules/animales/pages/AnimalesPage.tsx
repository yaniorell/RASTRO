import { PawPrint } from 'lucide-react'
import { PlaceholderPage } from '@/components/shared/placeholder-page'

/* PLACEHOLDER: reemplazar por la pantalla real del módulo. */
export default function AnimalesPage() {
  return (
    <PlaceholderPage
      title="Animales"
      description="Registra los animales que ingresan al refugio y sigue su estado."
      icon={PawPrint}
      owner="Integrante del módulo 3"
      planned={[
        'Registro de ingresos',
        'Catálogo de especies',
        'Datos del rescate',
        'Historial del animal',
        'Estado actual y cambios de estado',
      ]}
    />
  )
}
