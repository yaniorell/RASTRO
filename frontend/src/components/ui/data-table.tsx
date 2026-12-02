import { useMemo, useState, type ReactNode } from 'react'
import { ArrowDown, ArrowUp, ChevronsUpDown } from 'lucide-react'
import { cn } from '@/utils/cn'
import { EmptyState } from './empty-state'
import { Pagination } from './pagination'
import { Skeleton } from './skeleton'

export interface DataTableColumn<T> {
  id: string
  header: string
  /** Cómo se pinta la celda. */
  cell: (row: T) => ReactNode
  /** Si se define, la columna se puede ordenar por este valor. */
  sortValue?: (row: T) => string | number
  align?: 'left' | 'right' | 'center'
  /** En móvil (vista de tarjetas) se oculta esta columna. */
  hideOnMobile?: boolean
  className?: string
}

interface DataTableProps<T> {
  data: T[]
  columns: DataTableColumn<T>[]
  getRowId: (row: T) => string | number
  /** Descripción accesible de la tabla (lectores de pantalla). */
  caption: string
  loading?: boolean
  /** Filas por página. Sin valor, se muestran todas. */
  pageSize?: number
  emptyTitle?: string
  emptyDescription?: string
  emptyAction?: ReactNode
  className?: string
}

type SortState = { id: string; dir: 'asc' | 'desc' } | null

const alignClass = { left: 'text-left', right: 'text-right', center: 'text-center' }

export function DataTable<T>({
  data,
  columns,
  getRowId,
  caption,
  loading = false,
  pageSize,
  emptyTitle = 'Todavía no hay registros',
  emptyDescription,
  emptyAction,
  className,
}: DataTableProps<T>) {
  const [sort, setSort] = useState<SortState>(null)
  const [page, setPage] = useState(1)

  const sorted = useMemo(() => {
    if (!sort) return data
    const col = columns.find((c) => c.id === sort.id)
    if (!col?.sortValue) return data
    const get = col.sortValue
    return [...data].sort((a, b) => {
      const va = get(a)
      const vb = get(b)
      const cmp =
        typeof va === 'number' && typeof vb === 'number'
          ? va - vb
          : String(va).localeCompare(String(vb), 'es')
      return sort.dir === 'asc' ? cmp : -cmp
    })
  }, [data, columns, sort])

  const totalPages = pageSize ? Math.max(1, Math.ceil(sorted.length / pageSize)) : 1
  const currentPage = Math.min(page, totalPages)
  const rows = pageSize
    ? sorted.slice((currentPage - 1) * pageSize, currentPage * pageSize)
    : sorted

  function toggleSort(id: string) {
    setSort((s) =>
      s?.id !== id ? { id, dir: 'asc' } : s.dir === 'asc' ? { id, dir: 'desc' } : null,
    )
  }

  if (!loading && data.length === 0) {
    return (
      <div className={cn('rounded-lg border border-dashed border-border-strong', className)}>
        <EmptyState title={emptyTitle} description={emptyDescription} action={emptyAction} />
      </div>
    )
  }

  const [primaryCol, ...restCols] = columns

  return (
    <div className={className}>
      {/* ---- Escritorio / tablet: tabla real ---- */}
      <div className="hidden overflow-x-auto rounded-lg border border-border bg-surface md:block">
        <table className="w-full border-collapse text-sm">
          <caption className="sr-only">{caption}</caption>
          <thead>
            <tr className="border-b border-border bg-surface-sunken/60">
              {columns.map((col) => {
                const active = sort?.id === col.id
                const ariaSort = active
                  ? sort.dir === 'asc'
                    ? 'ascending'
                    : 'descending'
                  : col.sortValue
                    ? 'none'
                    : undefined
                return (
                  <th
                    key={col.id}
                    scope="col"
                    aria-sort={ariaSort}
                    className={cn(
                      'h-11 px-4 font-medium whitespace-nowrap text-muted-foreground',
                      alignClass[col.align ?? 'left'],
                      col.className,
                    )}
                  >
                    {col.sortValue ? (
                      <button
                        type="button"
                        onClick={() => toggleSort(col.id)}
                        className="-mx-1.5 inline-flex items-center gap-1 rounded-xs px-1.5 py-1 hover:bg-muted hover:text-foreground"
                      >
                        {col.header}
                        {active ? (
                          sort.dir === 'asc' ? (
                            <ArrowUp className="size-3.5" aria-hidden="true" />
                          ) : (
                            <ArrowDown className="size-3.5" aria-hidden="true" />
                          )
                        ) : (
                          <ChevronsUpDown className="size-3.5 opacity-50" aria-hidden="true" />
                        )}
                      </button>
                    ) : (
                      col.header
                    )}
                  </th>
                )
              })}
            </tr>
          </thead>
          <tbody>
            {loading
              ? Array.from({ length: pageSize ?? 5 }, (_, i) => (
                  <tr key={i} className="border-b border-border last:border-0">
                    {columns.map((col) => (
                      <td key={col.id} className="px-4 py-3.5">
                        <Skeleton className="h-4 w-3/4" />
                      </td>
                    ))}
                  </tr>
                ))
              : rows.map((row) => (
                  <tr
                    key={getRowId(row)}
                    className="border-b border-border transition-colors last:border-0 hover:bg-background/70"
                  >
                    {columns.map((col) => (
                      <td
                        key={col.id}
                        className={cn(
                          'px-4 py-3.5 align-middle',
                          alignClass[col.align ?? 'left'],
                          col.className,
                        )}
                      >
                        {col.cell(row)}
                      </td>
                    ))}
                  </tr>
                ))}
          </tbody>
        </table>
      </div>

      {/* ---- Móvil: una tarjeta por fila ---- */}
      <ul className="flex flex-col gap-2.5 md:hidden" aria-label={caption}>
        {loading
          ? Array.from({ length: 3 }, (_, i) => (
              <li key={i} className="rounded-md border border-border bg-surface p-4">
                <Skeleton className="mb-3 h-4 w-1/2" />
                <Skeleton className="h-3 w-3/4" />
              </li>
            ))
          : rows.map((row) => (
              <li
                key={getRowId(row)}
                className="rounded-md border border-border bg-surface p-4 shadow-xs"
              >
                <div className="font-medium">{primaryCol.cell(row)}</div>
                <dl className="mt-3 grid grid-cols-2 gap-x-4 gap-y-2.5 text-sm">
                  {restCols
                    .filter((c) => !c.hideOnMobile)
                    .map((col) => (
                      <div key={col.id} className="min-w-0">
                        <dt className="text-xs text-muted-foreground">{col.header}</dt>
                        <dd className="mt-0.5 truncate">{col.cell(row)}</dd>
                      </div>
                    ))}
                </dl>
              </li>
            ))}
      </ul>

      {pageSize && !loading && (
        <div className="mt-4 flex flex-col items-center justify-between gap-3 sm:flex-row">
          <p className="text-[0.8125rem] text-muted-foreground tabular">
            Mostrando {(currentPage - 1) * pageSize + 1}–
            {Math.min(currentPage * pageSize, sorted.length)} de {sorted.length}
          </p>
          <Pagination page={currentPage} totalPages={totalPages} onPageChange={setPage} />
        </div>
      )}
    </div>
  )
}
