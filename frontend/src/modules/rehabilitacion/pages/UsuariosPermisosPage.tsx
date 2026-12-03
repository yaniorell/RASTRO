import { getSession } from '@/services/auth/session'
import type { OrganizacionSesion } from '@/types/auth'
import { ROL_LABEL, type EstadoRevision } from '@/types/domain'
import { PageHeader } from '@/components/shared/page-header'
import { Badge } from '@/components/ui/badge'
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card'
import { DataTable, type DataTableColumn } from '@/components/ui/data-table'

const estadoOrganizacion: Record<EstadoRevision, string> = {
  pendiente: 'Pendiente',
  aprobada: 'Aprobada',
  rechazada: 'Rechazada',
}

export default function UsuariosPermisosPage() {
  const session = getSession()

  if (!session) {
    return (
      <p className="rounded-md border border-danger/30 bg-danger-soft p-3 text-sm text-danger" role="alert">
        La sesión expiró. Inicia sesión nuevamente para consultar tus permisos.
      </p>
    )
  }

  const { usuario } = session
  const columnas: DataTableColumn<OrganizacionSesion>[] = [
    {
      id: 'organizacion',
      header: 'Organización',
      sortValue: (organizacion) => organizacion.nombre,
      cell: (organizacion) => organizacion.nombre,
    },
    {
      id: 'rol',
      header: 'Rol',
      sortValue: (organizacion) => ROL_LABEL[organizacion.rol],
      cell: (organizacion) => <Badge tone="forest" size="sm">{ROL_LABEL[organizacion.rol]}</Badge>,
    },
    {
      id: 'estado',
      header: 'Estado',
      sortValue: (organizacion) => estadoOrganizacion[organizacion.estadoRevision],
      cell: (organizacion) => estadoOrganizacion[organizacion.estadoRevision],
    },
    {
      id: 'activa',
      header: 'Sesión activa',
      cell: (organizacion) =>
        organizacion.idOrganizacion === usuario.idOrganizacion
          ? <Badge tone="leaf" dot size="sm">Activa</Badge>
          : '—',
    },
  ]

  return (
    <>
      <PageHeader
        title="Mi acceso y permisos"
        description="Consulta tu cuenta, tus roles y las organizaciones disponibles en esta sesión."
      />

      <section className="mb-6 grid gap-4 sm:grid-cols-2">
        <Card>
          <CardHeader>
            <CardTitle>Cuenta</CardTitle>
            <CardDescription>Usuario autenticado actualmente.</CardDescription>
          </CardHeader>
          <CardContent>
            <p className="font-medium">{usuario.nombre}</p>
            <p className="text-sm text-muted-foreground">{usuario.correo}</p>
          </CardContent>
        </Card>
        <Card>
          <CardHeader>
            <CardTitle>Roles globales</CardTitle>
            <CardDescription>Permisos asociados a la cuenta en toda la plataforma.</CardDescription>
          </CardHeader>
          <CardContent className="flex flex-wrap gap-2">
            {usuario.rolesGlobales.length > 0
              ? usuario.rolesGlobales.map((rol) => (
                  <Badge key={rol} tone="forest" size="sm">{ROL_LABEL[rol]}</Badge>
                ))
              : <span className="text-sm text-muted-foreground">Sin roles globales.</span>}
          </CardContent>
        </Card>
      </section>

      <Card>
        <CardHeader>
          <div>
            <CardTitle>Organizaciones y roles</CardTitle>
            <CardDescription>
              La API aún no ofrece gestión de altas o cambios de miembros desde esta pantalla.
            </CardDescription>
          </div>
        </CardHeader>
        <CardContent>
          <DataTable
            caption="Organizaciones y permisos de la cuenta"
            data={usuario.organizaciones}
            columns={columnas}
            getRowId={(organizacion) => organizacion.idOrganizacion}
            emptyTitle="La cuenta no pertenece a organizaciones"
            emptyDescription="Tu acceso actual es global o ciudadano."
          />
        </CardContent>
      </Card>
    </>
  )
}
