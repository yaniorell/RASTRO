import { useEffect, useState } from 'react'
import { Link, useOutletContext } from 'react-router-dom'
import { Settings2 } from 'lucide-react'
import { PageHeader } from '@/components/shared/page-header'
import { Button } from '@/components/ui/button'
import { EmptyState } from '@/components/ui/empty-state'
import { Pagination } from '@/components/ui/pagination'
import { SearchBar } from '@/components/ui/search-bar'
import { Skeleton } from '@/components/ui/skeleton'
import type { UsuarioSesion } from '@/types/auth'
import { ErrorAviso } from '../components/error-aviso'
import { OrganizacionCard } from '../components/organizacion-card'
import { useApiData } from '../hooks/use-api-data'
import { organizacionesService } from '../services/organizaciones.service'

const TAMANO_PAGINA = 12
const BASE = '/dashboard/organizaciones'

/** Directorio de organizaciones aliadas (datos públicos: GET /api/v1/organizations). */
export default function OrganizacionesPage() {
  const [texto, setTexto] = useState('')
  const [busqueda, setBusqueda] = useState('')
  const [pagina, setPagina] = useState(1)

  // Espera 350 ms después de la última tecla antes de consultar la API.
  useEffect(() => {
    const t = setTimeout(() => {
      setBusqueda(texto.trim())
      setPagina(1)
    }, 350)
    return () => clearTimeout(t)
  }, [texto])

  const { data, error, cargando, recargar } = useApiData(
    (signal) =>
      organizacionesService.listar(
        { search: busqueda || undefined, pagina, tamanoPagina: TAMANO_PAGINA },
        { signal },
      ),
    [busqueda, pagina],
  )

  const totalPaginas = data ? Math.max(1, Math.ceil(data.total / data.tamanoPagina)) : 1
  const { user } = useOutletContext<{ user: UsuarioSesion }>()
  const esAdminOrg = user.rol === 'administradorOrganizacion'

  return (
    <>
      <PageHeader
        title="Organizaciones"
        description="Refugios y organizaciones de rescate de fauna silvestre aliados a la plataforma."
        actions={
          esAdminOrg && (
            <Button asChild variant="outline">
              <Link to={`${BASE}/gestion`}>
                <Settings2 aria-hidden="true" /> Gestionar mi organización
              </Link>
            </Button>
          )
        }
      />

      <SearchBar
        value={texto}
        onChange={setTexto}
        label="Buscar organizaciones"
        placeholder="Buscar por nombre…"
        className="mb-6 max-w-md"
      />

      {error ? (
        <ErrorAviso error={error} que="las organizaciones" onReintentar={recargar} />
      ) : cargando && !data ? (
        <ul className="grid gap-4 sm:grid-cols-2 xl:grid-cols-3" aria-label="Cargando organizaciones">
          {Array.from({ length: 6 }, (_, i) => (
            <li key={i}>
              <Skeleton className="h-52 rounded-lg" />
            </li>
          ))}
        </ul>
      ) : data && data.items.length === 0 ? (
        <div className="rounded-lg border border-dashed border-border-strong">
          <EmptyState
            title={busqueda ? 'Ninguna organización coincide' : 'Todavía no hay organizaciones aliadas'}
            description={
              busqueda
                ? `No encontramos organizaciones para «${busqueda}». Prueba con otro nombre.`
                : 'Las organizaciones aparecen aquí cuando su registro es aprobado.'
            }
            action={
              busqueda && (
                <Button variant="outline" onClick={() => setTexto('')}>
                  Limpiar búsqueda
                </Button>
              )
            }
          />
        </div>
      ) : (
        data && (
          <>
            <p className="mb-3 text-[0.8125rem] text-muted-foreground tabular" aria-live="polite">
              {data.total === 1 ? '1 organización' : `${data.total} organizaciones`}
              {busqueda && ` para «${busqueda}»`}
            </p>
            <ul
              className="grid gap-4 transition-opacity sm:grid-cols-2 xl:grid-cols-3 aria-busy:opacity-60"
              aria-busy={cargando}
            >
              {data.items.map((o) => (
                <li key={o.idOrganizacion}>
                  <OrganizacionCard organizacion={o} to={`${BASE}/${o.idOrganizacion}`} />
                </li>
              ))}
            </ul>
            <Pagination
              page={data.pagina}
              totalPages={totalPaginas}
              onPageChange={setPagina}
              className="mt-6 justify-center"
            />
          </>
        )
      )}
    </>
  )
}
