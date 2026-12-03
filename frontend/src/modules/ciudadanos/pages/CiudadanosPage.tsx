import { useEffect, useState } from 'react'
import { PageHeader } from '@/components/shared/page-header'
import { Badge } from '@/components/ui/badge'
import { Button } from '@/components/ui/button'
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card'
import { EmptyState } from '@/components/ui/empty-state'
import { Input } from '@/components/ui/input'
import { Tabs, TabsContent, TabsList, TabsTrigger } from '@/components/ui/tabs'
import { Textarea } from '@/components/ui/textarea'
import { ciudadanosService } from '../services/ciudadanos.service'
import type { PerfilCiudadano, ReporteCiudadanoResumen, SolicitudParticipacion } from '../types/ciudadanos.types'

export default function CiudadanosPage() {
  const [perfil, setPerfil] = useState<PerfilCiudadano | null>(null)
  const [reportes, setReportes] = useState<ReporteCiudadanoResumen[]>([])
  const [participaciones, setParticipaciones] = useState<SolicitudParticipacion[]>([])
  const [error, setError] = useState('')
  const [guardando, setGuardando] = useState(false)
  const [tipoIncidente, setTipoIncidente] = useState('otro')
  const [descripcionReporte, setDescripcionReporte] = useState('')
  const [departamentoReporte, setDepartamentoReporte] = useState('')
  const [municipioReporte, setMunicipioReporte] = useState('')
  const [zonaReporte, setZonaReporte] = useState('')
  const [evidenciaReporteId, setEvidenciaReporteId] = useState('')
  const [evidenciaArchivo, setEvidenciaArchivo] = useState<File | null>(null)
  const [orgParticipacion, setOrgParticipacion] = useState('')
  const [areaParticipacion, setAreaParticipacion] = useState('')
  const [mensajeParticipacion, setMensajeParticipacion] = useState('')

  useEffect(() => {
    void Promise.all([
      ciudadanosService.obtenerPerfil(),
      ciudadanosService.listarReportes({ pagina: 1, tamanoPagina: 20 }),
      ciudadanosService.listarParticipaciones({ pagina: 1, tamanoPagina: 20 }),
    ]).then(([p, r, s]) => {
      setPerfil(p)
      setReportes(r.items)
      setParticipaciones(s.items)
    }).catch((e: unknown) => setError(e instanceof Error ? e.message : 'No se pudieron cargar los datos'))
  }, [])

  async function guardarPerfil() {
    if (!perfil) return
    setGuardando(true)
    setError('')
    try {
      setPerfil(await ciudadanosService.actualizarPerfil(perfil))
    } catch (e) {
      setError(e instanceof Error ? e.message : 'No se pudo guardar el perfil')
    } finally {
      setGuardando(false)
    }
  }

  async function crearReporte() {
    setError('')
    try {
      const creado = await ciudadanosService.crearReporte({
        tipoIncidente,
        descripcion: descripcionReporte,
        fechaObservacionUtc: new Date().toISOString(),
        departamento: departamentoReporte,
        municipio: municipioReporte,
        zonaGeneral: zonaReporte,
        cantidadEstimada: 1,
      })
      setReportes((actuales) => [creado, ...actuales])
      setDescripcionReporte('')
    } catch (e) {
      setError(e instanceof Error ? e.message : 'No se pudo crear el reporte')
    }
  }

  async function subirEvidencia() {
    if (!evidenciaArchivo || !evidenciaReporteId) return
    setError('')
    try {
      await ciudadanosService.subirEvidencia(Number(evidenciaReporteId), evidenciaArchivo)
      setEvidenciaArchivo(null)
    } catch (e) {
      setError(e instanceof Error ? e.message : 'No se pudo subir la evidencia')
    }
  }

  async function crearParticipacion() {
    setError('')
    try {
      const creada = await ciudadanosService.crearParticipacion({
        idOrganizacion: Number(orgParticipacion),
        tipoReferencia: 'general',
        areaInteres: areaParticipacion,
        mensaje: mensajeParticipacion,
      })
      setParticipaciones((actuales) => [creada, ...actuales])
      setMensajeParticipacion('')
    } catch (e) {
      setError(e instanceof Error ? e.message : 'No se pudo crear la solicitud')
    }
  }

  return (
    <>
      <PageHeader
        title="Ciudadanos"
        description="Perfil, reportes de fauna y participación ciudadana."
        meta={<Badge tone="leaf" dot>Mi cuenta</Badge>}
      />

      {error && <div className="mb-4 rounded-lg border border-danger/30 bg-danger/5 p-3 text-sm text-danger">{error}</div>}

      <Tabs defaultValue="perfil">
        <TabsList>
          <TabsTrigger value="perfil">Mi perfil</TabsTrigger>
          <TabsTrigger value="reportes">Mis reportes ({reportes.length})</TabsTrigger>
          <TabsTrigger value="participaciones">Participación ({participaciones.length})</TabsTrigger>
        </TabsList>

        <TabsContent value="perfil">
          {perfil ? (
            <Card>
              <CardHeader><CardTitle>Datos complementarios</CardTitle></CardHeader>
              <CardContent className="grid gap-4 md:grid-cols-2">
                <label className="text-sm">Nombre
                  <Input value={perfil.nombre} onChange={(e) => setPerfil({ ...perfil, nombre: e.target.value })} />
                </label>
                <label className="text-sm">Teléfono
                  <Input value={perfil.telefono ?? ''} onChange={(e) => setPerfil({ ...perfil, telefono: e.target.value })} />
                </label>
                <label className="text-sm">Departamento
                  <Input value={perfil.departamento ?? ''} onChange={(e) => setPerfil({ ...perfil, departamento: e.target.value })} />
                </label>
                <label className="text-sm">Municipio
                  <Input value={perfil.municipio ?? ''} onChange={(e) => setPerfil({ ...perfil, municipio: e.target.value })} />
                </label>
                <label className="text-sm md:col-span-2">Zona de referencia
                  <Textarea value={perfil.zonaReferencia ?? ''} onChange={(e) => setPerfil({ ...perfil, zonaReferencia: e.target.value })} />
                </label>
                <label className="text-sm md:col-span-2">Habilidades y disponibilidad
                  <Textarea value={perfil.habilidades ?? ''} onChange={(e) => setPerfil({ ...perfil, habilidades: e.target.value })} />
                </label>
                <div className="md:col-span-2">
                  <Button onClick={() => void guardarPerfil()} disabled={guardando}>
                    {guardando ? 'Guardando…' : 'Guardar perfil'}
                  </Button>
                </div>
              </CardContent>
            </Card>
          ) : <EmptyState title="Perfil no disponible" description="Inicia sesión como ciudadano para consultar tu perfil." />}
        </TabsContent>

        <TabsContent value="reportes">
          <Card className="mb-4">
            <CardHeader><CardTitle>Crear reporte</CardTitle></CardHeader>
            <CardContent className="grid gap-3 md:grid-cols-2">
              <label className="text-sm">Tipo
                <Input value={tipoIncidente} onChange={(e) => setTipoIncidente(e.target.value)} />
              </label>
              <label className="text-sm">Departamento
                <Input value={departamentoReporte} onChange={(e) => setDepartamentoReporte(e.target.value)} />
              </label>
              <label className="text-sm">Municipio
                <Input value={municipioReporte} onChange={(e) => setMunicipioReporte(e.target.value)} />
              </label>
              <label className="text-sm">Zona general
                <Input value={zonaReporte} onChange={(e) => setZonaReporte(e.target.value)} />
              </label>
              <label className="text-sm md:col-span-2">Descripción
                <Textarea value={descripcionReporte} onChange={(e) => setDescripcionReporte(e.target.value)} />
              </label>
              <div className="md:col-span-2"><Button onClick={() => void crearReporte()}>Crear reporte</Button></div>
            </CardContent>
          </Card>

          <Card className="mb-4">
            <CardHeader><CardTitle>Adjuntar evidencia</CardTitle></CardHeader>
            <CardContent className="flex flex-wrap items-end gap-3">
              <label className="text-sm">ID de reporte
                <Input value={evidenciaReporteId} onChange={(e) => setEvidenciaReporteId(e.target.value)} inputMode="numeric" />
              </label>
              <label className="text-sm">Imagen JPEG, PNG o WebP
                <Input type="file" accept="image/jpeg,image/png,image/webp" onChange={(e) => setEvidenciaArchivo(e.target.files?.[0] ?? null)} />
              </label>
              <Button variant="outline" onClick={() => void subirEvidencia()} disabled={!evidenciaArchivo || !evidenciaReporteId}>Subir</Button>
            </CardContent>
          </Card>

          {reportes.length === 0 ? (
            <EmptyState title="Sin reportes" description="Todavía no has registrado reportes de animales en riesgo." />
          ) : (
            <div className="grid gap-3">
              {reportes.map((r) => (
                <Card key={r.idReporte}>
                  <CardHeader className="pb-2">
                    <CardTitle className="flex items-center justify-between text-base">
                      <span>{r.tipoIncidente} · {r.especieObservada ?? 'Especie no indicada'}</span>
                      <Badge tone="sand">{r.estado}</Badge>
                    </CardTitle>
                  </CardHeader>
                  <CardContent className="text-sm text-muted-foreground">
                    <p>{r.zonaGeneral}, {r.municipio} · {r.cantidadEvidencias} evidencias</p>
                    <p className="mt-1">Seguimiento: {r.codigoSeguimiento}</p>
                  </CardContent>
                </Card>
              ))}
            </div>
          )}
        </TabsContent>

        <TabsContent value="participaciones">
          <Card className="mb-4">
            <CardHeader><CardTitle>Nueva solicitud</CardTitle></CardHeader>
            <CardContent className="grid gap-3 md:grid-cols-2">
              <label className="text-sm">ID de organización
                <Input value={orgParticipacion} onChange={(e) => setOrgParticipacion(e.target.value)} inputMode="numeric" />
              </label>
              <label className="text-sm">Área de interés
                <Input value={areaParticipacion} onChange={(e) => setAreaParticipacion(e.target.value)} />
              </label>
              <label className="text-sm md:col-span-2">Mensaje
                <Textarea value={mensajeParticipacion} onChange={(e) => setMensajeParticipacion(e.target.value)} />
              </label>
              <div className="md:col-span-2"><Button onClick={() => void crearParticipacion()}>Enviar solicitud</Button></div>
            </CardContent>
          </Card>

          {participaciones.length === 0 ? (
            <EmptyState title="Sin solicitudes" description="Puedes solicitar participar en campañas o necesidades abiertas." />
          ) : (
            <div className="grid gap-3">
              {participaciones.map((p) => (
                <Card key={p.idSolicitud}>
                  <CardHeader className="pb-2"><CardTitle className="text-base">{p.tituloReferencia ?? p.nombreOrganizacion}</CardTitle></CardHeader>
                  <CardContent className="text-sm text-muted-foreground">
                    <div className="flex items-center justify-between"><span>{p.areaInteres}</span><Badge tone="sand">{p.estado}</Badge></div>
                    {p.respuestaOrganizacion && <p className="mt-2">Respuesta: {p.respuestaOrganizacion}</p>}
                  </CardContent>
                </Card>
              ))}
            </div>
          )}
        </TabsContent>
      </Tabs>
    </>
  )
}
