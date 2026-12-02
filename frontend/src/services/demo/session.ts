import type { Organizacion, Usuario } from '@/types/domain'

/*
 * ⚠ DATOS DE EJEMPLO.
 * Sesión simulada hasta que el módulo 5 (roles y permisos) conecte la autenticación real.
 * Los nombres son inventados.
 */
export const demoUser: Usuario = {
  idUsuario: 1,
  nombre: 'Lucía Vaca',
  correo: 'lucia.vaca@ejemplo.org',
  rol: 'administradorOrganizacion',
  idOrganizacion: 1,
}

export const demoOrganizations: Organizacion[] = [
  {
    idOrganizacion: 1,
    nombre: 'Refugio piloto (ejemplo)',
    correo: 'contacto@refugio-ejemplo.org',
    estadoRevision: 'aprobada',
    fechaRegistro: '2026-03-01T00:00:00',
  },
]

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
