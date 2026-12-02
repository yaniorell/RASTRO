import { Ban, Camera, Hand, MapPin } from 'lucide-react'
import { Button } from '@/components/ui/button'
import { Modal } from '@/components/ui/modal'
import { Notification } from '@/components/ui/notification'

const tips = [
  { icon: Hand, text: 'No lo toques ni intentes alimentarlo. Puede estar asustado o transmitir enfermedades.' },
  { icon: MapPin, text: 'Anota la zona y una referencia cercana. No compartas la ubicación exacta en redes sociales.' },
  { icon: Camera, text: 'Si puedes, toma una foto a distancia para que el equipo evalúe su estado.' },
  { icon: Ban, text: 'Si lo ves en venta, no lo compres: eso financia el tráfico. Avisa a la autoridad ambiental.' },
]

interface ReportInfoModalProps {
  open: boolean
  onOpenChange: (open: boolean) => void
}

/**
 * PLACEHOLDER del flujo de reporte. El formulario real lo construye el módulo
 * "Ciudadanos y participación"; mientras tanto se muestran pautas útiles.
 */
export function ReportInfoModal({ open, onOpenChange }: ReportInfoModalProps) {
  return (
    <Modal
      open={open}
      onOpenChange={onOpenChange}
      title="Viste un animal en peligro"
      description="Mientras habilitamos el formulario de reportes, esto es lo que puedes hacer ahora."
      footer={<Button onClick={() => onOpenChange(false)}>Entendido</Button>}
    >
      <ul className="space-y-3.5">
        {tips.map((t) => (
          <li key={t.text} className="flex gap-3 text-[0.9375rem] leading-relaxed">
            <t.icon className="mt-0.5 size-5 shrink-0 text-leaf-text" aria-hidden="true" />
            {t.text}
          </li>
        ))}
      </ul>
      <Notification tone="warning" title="Formulario en desarrollo" className="mt-5">
        Lo construye el módulo Ciudadanos y participación.
      </Notification>
    </Modal>
  )
}
