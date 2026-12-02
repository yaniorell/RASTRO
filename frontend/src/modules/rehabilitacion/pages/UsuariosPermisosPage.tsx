import { useEffect, useState, type FormEvent } from 'react'
import { Plus, Search } from 'lucide-react'
import { PageHeader } from '@/components/shared/page-header'
import { SampleDataBadge } from '@/components/shared/sample-data-badge'
import { Badge } from '@/components/ui/badge'
import { Button } from '@/components/ui/button'
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card'
import { DataTable, type DataTableColumn } from '@/components/ui/data-table'
import { Field } from '@/components/ui/field'
import { Input } from '@/components/ui/input'
import { Modal } from '@/components/ui/modal'
import { toast } from '@/hooks/use-toast'
import { rehabilitacionService } from '../services/rehabilitacion.service'
import type { UsuarioPermiso } from '../types/rehabilitacion.types'

export default function UsuariosPermisosPage() {
  const [usuarios, setUsuarios] = useState<UsuarioPermiso[]>([])
  const [cargando, setCargando] = useState(true)
  const [error, setError] = useState<string | null>(null)
  const [busqueda, setBusqueda] = useState('')
  const [dialogoAbierto, setDialogoAbierto] = useState(false)
  const [guardando, setGuardando] = useState(false)
  const [errorFormulario, setErrorFormulario] = useState<string | null>(null)

  useEffect(() => {
    let activo = true

    rehabilitacionService.listarUsuarios({ pagina: 1, busqueda })
      .then((respuesta) => {
        if (!activo) return
        setUsuarios(respuesta.items)
        setError(null)
      })
      .catch((ex: unknown) => {
        if (!activo) return
        setError(ex instanceof Error ? ex.message : 'No se pudo cargar los usuarios.')
      })
      .finally(() => {
        if (activo) setCargando(false)
      })

    return () => {
      activo = false
    }
  }, [busqueda])

  async function crearUsuario(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    setGuardando(true)
    setErrorFormulario(null)
    const formData = new FormData(event.currentTarget)

    try {
      const creado = await rehabilitacionService.crearUsuario({
        nombre: String(formData.get('nombre')).trim(),
        correo: String(formData.get('correo')).trim(),
        organizacion: String(formData.get('organizacion')).trim(),
        rol: String(formData.get('rol')) as UsuarioPermiso['rol'],
        activo: true,
      })
      setUsuarios((actuales) => [
        creado,
        ...actuales.filter((usuario) => usuario.idUsuario !== creado.idUsuario),
      ])
      setDialogoAbierto(false)
      toast({ title: 'Usuario agregado', tone: 'success' })
    } catch (ex: unknown) {
      const mensaje = ex instanceof Error ? ex.message : 'No se pudo agregar el usuario.'
      setErrorFormulario(mensaje)
      toast({ title: 'No se pudo agregar', description: mensaje, tone: 'danger' })
    } finally {
      setGuardando(false)
    }
  }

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
          <Button onClick={() => { setErrorFormulario(null); setDialogoAbierto(true) }}>
            <Plus aria-hidden="true" /> Agregar usuario
          </Button>
        }
      />

      <Card>
        <CardHeader>
          <div>
            <CardTitle>Usuarios internos</CardTitle>
            <CardDescription>{usuarios.length} usuarios devueltos por la API.</CardDescription>
          </div>
          <div className="relative w-full max-w-xs">
            <Search className="absolute left-3 top-1/2 size-4 -translate-y-1/2 text-muted-foreground" aria-hidden="true" />
            <Input
              className="pl-9"
              value={busqueda}
              onChange={(event) => {
                setCargando(true)
                setBusqueda(event.target.value)
              }}
              placeholder="Buscar usuario o rol"
              aria-label="Buscar usuario"
            />
          </div>
        </CardHeader>
        <CardContent>
          {error && (
            <p className="mb-4 rounded-md border border-danger/30 bg-danger-soft p-3 text-sm text-danger" role="alert">
              {error}
            </p>
          )}
          <DataTable
            caption="Usuarios y permisos"
            data={usuarios}
            columns={columnas}
            getRowId={(usuario) => usuario.idUsuario}
            loading={cargando}
            emptyTitle="No se encontraron usuarios"
            emptyDescription="Prueba con otro nombre, correo o rol."
          />
        </CardContent>
      </Card>

      <Modal
        open={dialogoAbierto}
        onOpenChange={setDialogoAbierto}
        title="Agregar usuario interno"
        description="Registra un usuario y asígnale su rol dentro de la organización."
        footer={
          <>
            <Button type="button" variant="outline" onClick={() => setDialogoAbierto(false)}>Cancelar</Button>
            <Button type="submit" form="form-usuario-rehabilitacion" loading={guardando}>Guardar usuario</Button>
          </>
        }
      >
        <form id="form-usuario-rehabilitacion" onSubmit={crearUsuario} className="grid gap-4">
          {errorFormulario && <p className="text-sm text-danger" role="alert">{errorFormulario}</p>}
          <Field label="Nombre completo" required><Input name="nombre" minLength={2} required /></Field>
          <Field label="Correo electrónico" required><Input name="correo" type="email" required /></Field>
          <Field label="Organización" required><Input name="organizacion" minLength={2} required /></Field>
          <Field label="Rol">
            <select name="rol" defaultValue="Cuidador" className="h-10 w-full rounded-md border border-input bg-surface px-3 text-sm">
              <option>Administrador de plataforma</option>
              <option>Administrador de organización</option>
              <option>Veterinario</option>
              <option>Cuidador</option>
            </select>
          </Field>
        </form>
      </Modal>
    </>
  )
}
