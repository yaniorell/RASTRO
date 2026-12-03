export interface DemoNotification {
  id: number
  title: string
  time: string
  unread: boolean
}

export const demoNotifications: DemoNotification[] = [
  { id: 1, title: 'Nuevo reporte ciudadano: paraba herida en Warnes', time: 'Hace 12 min', unread: true },
  { id: 2, title: 'Control veterinario pendiente para «Kiri» (tapir)', time: 'Hace 1 h', unread: true },
  { id: 3, title: 'La campaña «Fauna no es mascota» fue publicada', time: 'Ayer', unread: false },
]
