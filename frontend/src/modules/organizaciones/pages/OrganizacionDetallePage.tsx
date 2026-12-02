import { Link, useParams } from 'react-router-dom'
import { ArrowLeft, Mail, MapPin, Phone } from 'lucide-react'
import { PageHeader } from '@/components/shared/page-header'
import { Avatar } from '@/components/ui/avatar'
import { Button } from '@/components/ui/button'
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card'
import { EmptyState } from '@/components/ui/empty-state'
import { LoadingState } from '@/components/ui/loading-state'
import { Tabs, TabsContent, TabsList, TabsTrigger } from '@/components/ui/tabs'
import { ApiError } from '@/services/apiClient'
import {
  CampanasLista,
  CanalesLista,
  NecesidadesLista,
  PublicacionesLista,
} from '../components/contenido-publico'
import { ErrorAviso } from '../components/error-aviso'
import { SeccionApi } from '../components/seccion-api'
import { useApiData } from '../hooks/use-api-data'
import { mensajeDeError } from '../services/api-errors'
import { organizacionesService as svc } from '../services/organizaciones.service'

const BASE = '/dashboard/organizaciones'

/** Perfil público de una organización: datos, publicaciones, campañas y cómo apoyar. */
export default function OrganizacionDetallePage() {
  const { id } = useParams()
  const idOrganizacion = Number(id)
  const idValido = Number.isInteger(idOrganizacion) && idOrganizacion > 0

  const org = useApiData((signal) => svc.obtener(idOrganizacion, { signal }), [idOrganizacion])
  // Las 4 listas se piden en paralelo; cada sección maneja su propio estado.
  const publicaciones = useApiData((s) => svc.publicaciones(idOrganizacion, { signal: s }), [idOrganizacion])
  const campanas = useApiData((s) => svc.campanas(idOrganizacion, { signal: s }), [idOrganizacion])
  const necesidades = useApiData((s) => svc.necesidades(idOrganizacion, { signal: s }), [idOrganizacion])
  const canales = useApiData((s) => svc.canalesDonacion(idOrganizacion, { signal: s }), [idOrganizacion])

  const volver = (
    <Button asChild variant="outline">
      <Link to={BASE}>
        <ArrowLeft aria-hidden="true" /> Volver al directorio
      </Link>
    </Button>
  )

  if (!idValido || (org.error instanceof ApiError && org.error.status === 404)) {
    return (
      <EmptyState
        title="Organización no encontrada"
        description={
          org.error ? mensajeDeError(org.error) : 'El enlace no corresponde a ninguna organización.'
        }
        action={volver}
      />
    )
  }
  if (org.error) {
    return (
      <ErrorAviso error={org.error} que="los datos de la organización" onReintentar={org.recargar} />
    )
  }
  if (org.cargando || !org.data) return <LoadingState message="Cargando organización…" />

  const o = org.data

  return (
    <>
      <PageHeader
        title={o.nombre}
        breadcrumbs={[{ label: 'Organizaciones', to: BASE }, { label: o.nombre }]}
        actions={volver}
      />

      <div className="grid gap-6 lg:grid-cols-[minmax(0,1fr)_22rem]">
        <div className="flex min-w-0 flex-col gap-6">
          <Card>
            <CardContent className="flex flex-col gap-4 sm:flex-row sm:items-start">
              <Avatar name={o.nombre} src={o.logoUrl ?? undefined} size="lg" />
              <div className="min-w-0">
                {o.descripcion ? (
                  <p className="max-w-2xl text-[0.9375rem] whitespace-pre-line">{o.descripcion}</p>
                ) : (
                  <p className="text-sm text-muted-foreground">Sin descripción.</p>
                )}
                <dl className="mt-4 flex flex-col gap-2 text-sm text-muted-foreground sm:flex-row sm:flex-wrap sm:gap-x-6">
                  {o.direccion && (
                    <div className="flex items-center gap-2">
                      <MapPin className="size-4 shrink-0" aria-hidden="true" />
                      <dt className="sr-only">Dirección</dt>
                      <dd>{o.direccion}</dd>
                    </div>
                  )}
                  {o.telefono && (
                    <div className="flex items-center gap-2">
                      <Phone className="size-4 shrink-0" aria-hidden="true" />
                      <dt className="sr-only">Teléfono</dt>
                      <dd>
                        <a href={`tel:${o.telefono}`} className="hover:text-foreground hover:underline">
                          {o.telefono}
                        </a>
                      </dd>
                    </div>
                  )}
                  <div className="flex items-center gap-2">
                    <Mail className="size-4 shrink-0" aria-hidden="true" />
                    <dt className="sr-only">Correo</dt>
                    <dd>
                      <a href={`mailto:${o.correo}`} className="hover:text-foreground hover:underline">
                        {o.correo}
                      </a>
                    </dd>
                  </div>
                </dl>
              </div>
            </CardContent>
          </Card>

          <Tabs defaultValue="publicaciones">
            <TabsList aria-label="Contenido de la organización">
              <TabsTrigger value="publicaciones">Publicaciones</TabsTrigger>
              <TabsTrigger value="campanas">Campañas activas</TabsTrigger>
            </TabsList>
            <TabsContent value="publicaciones">
              <SeccionApi
                {...publicaciones}
                que="las publicaciones"
                vacioTitulo="Sin publicaciones todavía"
                vacioDescripcion="Cuando la organización publique novedades, aparecerán aquí."
              >
                {(items) => <PublicacionesLista items={items} />}
              </SeccionApi>
            </TabsContent>
            <TabsContent value="campanas">
              <SeccionApi
                {...campanas}
                que="las campañas"
                vacioTitulo="No hay campañas activas"
                vacioDescripcion="Las campañas de concientización y recolección aparecerán aquí."
              >
                {(items) => <CampanasLista items={items} />}
              </SeccionApi>
            </TabsContent>
          </Tabs>
        </div>

        <aside className="flex flex-col gap-6" aria-label="Cómo apoyar">
          <Card>
            <CardHeader>
              <div>
                <CardTitle>Necesidades</CardTitle>
                <CardDescription>Lo que la organización necesita hoy.</CardDescription>
              </div>
            </CardHeader>
            <CardContent>
              <SeccionApi
                {...necesidades}
                que="las necesidades"
                vacioTitulo="Sin necesidades abiertas"
                esqueletos={3}
              >
                {(items) => <NecesidadesLista items={items} />}
              </SeccionApi>
            </CardContent>
          </Card>

          <Card>
            <CardHeader>
              <div>
                <CardTitle>Canales de donación</CardTitle>
                <CardDescription>
                  Las donaciones se hacen directamente por los canales oficiales de la organización.
                  RASTRO no recibe ni administra fondos.
                </CardDescription>
              </div>
            </CardHeader>
            <CardContent>
              <SeccionApi
                {...canales}
                que="los canales de donación"
                vacioTitulo="Sin canales publicados"
                vacioDescripcion="Contacta a la organización por correo para saber cómo apoyar."
              >
                {(items) => <CanalesLista items={items} />}
              </SeccionApi>
            </CardContent>
          </Card>
        </aside>
      </div>
    </>
  )
}
