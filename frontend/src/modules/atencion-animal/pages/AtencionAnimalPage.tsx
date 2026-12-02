import { Stethoscope } from 'lucide-react'
import { PlaceholderPage } from '@/components/shared/placeholder-page'

/* PLACEHOLDER: reemplazar por la pantalla real del módulo. */
export default function AtencionAnimalPage() {
  return (
    <PlaceholderPage
      title="Atención y cuidado"
      description="Información veterinaria y de cuidados. Es privada: solo la ve el personal autorizado."
      icon={Stethoscope}
      owner="Integrante del módulo 4"
      planned={[
        'Historial veterinario',
        'Diagnósticos y tratamientos',
        'Planes de alimentación',
        'Recintos',
        'Asignación de cuidadores',
      ]}
    />
  )
}
