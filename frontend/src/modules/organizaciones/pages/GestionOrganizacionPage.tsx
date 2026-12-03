import { useCallback, useState } from 'react'
import { Link, useOutletContext } from 'react-router-dom'
import { Eye } from 'lucide-react'
import { PageHeader } from '@/components/shared/page-header'
import { Button } from '@/components/ui/button'
import { EmptyState } from '@/components/ui/empty-state'
import { Notification } from '@/components/ui/notification'
import { Tabs, TabsContent, TabsList, TabsTrigger } from '@/components/ui/tabs'
import type { UsuarioSesion } from '@/types/auth'
import { CampanasGestion } from '../components/gestion/campanas-gestion'
import { CanalesGestion } from '../components/gestion/canales-gestion'
import { NecesidadesGestion } from '../components/gestion/necesidades-gestion'
import { PublicacionesGestion } from '../components/gestion/publicaciones-gestion'

const BASE = '/dashboard/organizaciones'

/** Panel del administrador de organización: contenido que se muestra en el perfil público. */
export default function GestionOrganizacionPage() {
  // Usuario de la sesión real (lo entrega DashboardLayout por el contexto del Outlet).
  const { user: usuario } = useOutletContext<{ user: UsuarioSesion }>()
  const idOrganizacion = usuario.idOrganizacion

  // Se activa la primera vez que alguna pestaña recibe un 401 de la API.
  const [sinSesion, setSinSesion] = useState(false)
  const marcarSinSesion = useCallback(() => setSinSesion(true), [])

  if (usuario.rol !== 'administradorOrganizacion' || !idOrganizacion) {
    return (
      <EmptyState
        title="Esta sección es para administradores de organización"
        description="Solo quien administra una organización puede gestionar su contenido."
        action={
          <Button asChild variant="outline">
            <Link to={BASE}>Ver organizaciones</Link>
          </Button>
        }
      />
    )
  }

  return (
    <>
      <PageHeader
        title="Gestionar mi organización"
        description="Publicaciones, campañas, necesidades y canales de donación que la ciudadanía ve en tu perfil."
        actions={
          <Button asChild variant="outline">
            <Link to={`${BASE}/${idOrganizacion}`}>
              <Eye aria-hidden="true" /> Ver perfil público
            </Link>
          </Button>
        }
      />

      {/* Solo aparece si la API respondió 401 (el módulo 5 aún no conecta el inicio de sesión). */}
      {sinSesion && (
        <Notification tone="info" title="Inicio de sesión pendiente" className="mb-6">
          Estas acciones necesitan una sesión con token. Hasta que la autenticación esté conectada,
          la API responderá «No autorizado» y verás su mensaje aquí.
        </Notification>
      )}

      <Tabs defaultValue="publicaciones">
        <TabsList aria-label="Contenido de la organización">
          <TabsTrigger value="publicaciones">Publicaciones</TabsTrigger>
          <TabsTrigger value="campanas">Campañas</TabsTrigger>
          <TabsTrigger value="necesidades">Necesidades</TabsTrigger>
          <TabsTrigger value="canales">Canales de donación</TabsTrigger>
        </TabsList>
        <TabsContent value="publicaciones">
          <PublicacionesGestion idOrganizacion={idOrganizacion} onNoAutorizado={marcarSinSesion} />
        </TabsContent>
        <TabsContent value="campanas">
          <CampanasGestion idOrganizacion={idOrganizacion} onNoAutorizado={marcarSinSesion} />
        </TabsContent>
        <TabsContent value="necesidades">
          <NecesidadesGestion idOrganizacion={idOrganizacion} onNoAutorizado={marcarSinSesion} />
        </TabsContent>
        <TabsContent value="canales">
          <CanalesGestion idOrganizacion={idOrganizacion} onNoAutorizado={marcarSinSesion} />
        </TabsContent>
      </Tabs>
    </>
  )
}
