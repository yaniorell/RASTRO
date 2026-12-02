import { ShieldCheck } from 'lucide-react'
import { PlaceholderPage } from '@/components/shared/placeholder-page'

/* PLACEHOLDER: reemplazar por la pantalla real de usuarios y permisos. */
export default function UsuariosPermisosPage() {
  return (
    <PlaceholderPage
      title="Usuarios y permisos"
      description="Administra quién accede a la plataforma y qué puede hacer cada rol."
      icon={ShieldCheck}
      owner="Integrante del módulo 5"
      planned={[
        'Alta y baja de usuarios',
        'Asignación de roles',
        'Permisos por rol y por organización',
        'Inicio y cierre de sesión',
      ]}
    />
  )
}
