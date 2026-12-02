import { useMemo, useState } from 'react'
import { Plus, Search } from 'lucide-react'
import { PageHeader } from '@/components/shared/page-header'
import { SampleDataBadge } from '@/components/shared/sample-data-badge'
import { Badge } from '@/components/ui/badge'
import { Button } from '@/components/ui/button'
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card'
import { DataTable, type DataTableColumn } from '@/components/ui/data-table'
import { Input } from '@/components/ui/input'
import { toast } from '@/hooks/use-toast'
import { rehabilitacionService } from '../services/rehabilitacion.service'
import type { UsuarioPermiso } from '../types/rehabilitacion.types'

export default function UsuariosPermisosPage() {
  const usuarios = rehabilitacionService.listarUsuariosDemo()
  const [busqueda, setBusqueda] = useState('')

  const filtrados = useMemo(() => {
    const termino = busqueda.trim().toLocaleLowerCase()
    if (!termino) return usuarios
    return usuarios.filter((usuario) =>
      `${usuario.nombre} ${usuario.correo} ${usuario.rol} ${usuario.organizacion}`
        .toLocaleLowerCase()
        .includes(termino),
    )
  }, [busqueda, usuarios])

  const columnas: DataTableColumn<UsuarioPermiso>[] = [
    {
      id: 'usuario',
      header: 'Usuario',
      sortValue: (usuario) => usuario.nombre,
      cell: (usuario) => (
        <span className="flex flex-col">
          <span className="font-medium">{usuario.nombre}</span>
          <span className="text-xs text-muted-foreground">{usuario.correo}</span>
        </span>
      ),
    },
    {
      id: 'rol',
      header: 'Rol',
      sortValue: (usuario) => usuario.rol,
      cell: (usuario) => <Badge tone="forest" size="sm">{usuario.rol}</Badge>,
    },
    {
      id: 'organizacion',
      header: 'Organización',
      sortValue: (usuario) => usuario.organizacion,
      cell: (usuario) => usuario.organizacion,
    },
    {
      id: 'estado',
      header: 'Estado',
      sortValue: (usuario) => (usuario.activo ? 'Activo' : 'Inactivo'),
      cell: (usuario) => (
        <Badge tone={usuario.activo ? 'leaf' : 'neutral'} dot size="sm">
          {usuario.activo ? 'Activo' : 'Inactivo'}
        </Badge>
      ),
    },
  ]

  return (
    <>
      <PageHeader
        title="Usuarios y permisos"
        description="Consulta los usuarios internos y los roles que pueden gestionar procesos de rehabilitación."
        meta={<SampleDataBadge />}
        actions={
          <Button
            onClick={() =>
              toast({
                title: 'Alta de usuario',
                description: 'La pantalla de creación se conectará al servicio de usuarios.',
                tone: 'info',
              })
            }
          >
            <Plus aria-hidden="true" /> Agregar usuario
          </Button>
        }
      />

      <Card>
        <CardHeader>
          <div>
            <CardTitle>Usuarios internos</CardTitle>
            <CardDescription>{usuarios.length} usuarios registrados en los datos de demostración.</CardDescription>
          </div>
          <div className="relative w-full max-w-xs">
            <Search className="absolute left-3 top-1/2 size-4 -translate-y-1/2 text-muted-foreground" aria-hidden="true" />
            <Input
              className="pl-9"
              value={busqueda}
              onChange={(event) => setBusqueda(event.target.value)}
              placeholder="Buscar usuario o rol"
              aria-label="Buscar usuario"
            />
          </div>
        </CardHeader>
        <CardContent>
          <DataTable
            caption="Usuarios y permisos"
            data={filtrados}
            columns={columnas}
            getRowId={(usuario) => usuario.idUsuario}
            emptyTitle="No se encontraron usuarios"
            emptyDescription="Prueba con otro nombre, correo o rol."
          />
        </CardContent>
      </Card>
    </>
  )
}
