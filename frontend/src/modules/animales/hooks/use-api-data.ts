import {
  useCallback,
  useEffect,
  useLayoutEffect,
  useRef,
  useState,
  type DependencyList,
} from 'react'
import { esCancelacion } from '../services/api-errors'

interface Resultado<T> {
  clave: string | null
  data: T | undefined
  error: unknown
}

/**
 * Carga datos de la API con cancelación automática (AbortSignal) y recarga manual.
 */
export function useApiData<T>(cargar: (signal: AbortSignal) => Promise<T>, deps: DependencyList) {
  const [version, setVersion] = useState(0)
  const [resultado, setResultado] = useState<Resultado<T>>({
    clave: null,
    data: undefined,
    error: undefined,
  })
  const clave = JSON.stringify([...deps, version])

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
    error: cargando ? undefined : resultado.error,
    cargando,
    recargar,
    setData,
  }
}
