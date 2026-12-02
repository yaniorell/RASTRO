import { useCallback, useEffect, useLayoutEffect, useRef, useState, type DependencyList } from 'react'
import { esCancelacion } from '../services/api-errors'

interface Resultado<T> {
  /** Clave de la petición que produjo este resultado. */
  clave: string | null
  data: T | undefined
  error: unknown
}

/**
 * Carga datos de la API y expone { data, error, cargando, recargar, setData }.
 *
 * - `cargar` recibe un AbortSignal: si el componente se desmonta o cambian las
 *   dependencias, la petición anterior se cancela y su respuesta se ignora.
 * - `cargando` no se guarda en el estado: se deriva comparando la clave de lo
 *   que se pidió (deps + versión) con la clave del último resultado recibido.
 * - Mientras carga, `data` conserva el resultado anterior (útil al paginar).
 * - `recargar()` vuelve a pedir los datos (p. ej. botón «Reintentar»).
 * - `setData` actualiza la lista localmente tras crear/editar/borrar.
 */
export function useApiData<T>(cargar: (signal: AbortSignal) => Promise<T>, deps: DependencyList) {
  const [version, setVersion] = useState(0)
  const [resultado, setResultado] = useState<Resultado<T>>({
    clave: null,
    data: undefined,
    error: undefined,
  })
  const clave = JSON.stringify([...deps, version])

  // `cargar` es una función nueva en cada render: guardamos la última en una ref
  // para que el efecto dependa solo de `clave` y no se repita en cada render.
  const cargarRef = useRef(cargar)
  useLayoutEffect(() => {
    cargarRef.current = cargar
  })

  useEffect(() => {
    const controller = new AbortController()
    cargarRef.current(controller.signal).then(
      (data) => setResultado({ clave, data, error: undefined }),
      (error: unknown) => {
        if (!esCancelacion(error)) setResultado({ clave, data: undefined, error })
      },
    )
    return () => controller.abort()
  }, [clave])

  const recargar = useCallback(() => setVersion((v) => v + 1), [])
  const setData = useCallback(
    (actualizar: (prev: T | undefined) => T) =>
      setResultado((r) => ({ ...r, data: actualizar(r.data) })),
    [],
  )

  const cargando = resultado.clave !== clave
  return {
    data: resultado.data,
    // Un error viejo no se muestra mientras se reintenta.
    error: cargando ? undefined : resultado.error,
    cargando,
    recargar,
    setData,
  }
}
