import { useMemo } from 'react'
import { cn } from '@/utils/cn'

interface TopoPatternProps {
  /** Número de curvas de nivel concéntricas. */
  rings?: number
  /** Cambia la forma del "cerro" (valores distintos = patrones distintos, siempre iguales en cada render). */
  seed?: number
  className?: string
}

/** Contorno irregular cerrado: radio base deformado con dos ondas senoidales. */
function contour(radius: number, seed: number, cx: number, cy: number) {
  const n = 64
  const pts: [number, number][] = []
  for (let i = 0; i < n; i++) {
    const a = (i / n) * Math.PI * 2
    const r =
      radius *
      (1 +
        0.13 * Math.sin(3 * a + seed) +
        0.07 * Math.sin(5 * a + seed * 1.7) +
        0.04 * Math.cos(2 * a - seed * 0.6))
    pts.push([cx + Math.cos(a) * r, cy + Math.sin(a) * r * 0.82])
  }
  // Curva suave: cuadráticas que pasan por los puntos medios.
  const mid = (p: [number, number], q: [number, number]) => [(p[0] + q[0]) / 2, (p[1] + q[1]) / 2]
  const start = mid(pts[n - 1], pts[0])
  let d = `M${start[0].toFixed(1)} ${start[1].toFixed(1)}`
  for (let i = 0; i < n; i++) {
    const p = pts[i]
    const m = mid(p, pts[(i + 1) % n])
    d += `Q${p[0].toFixed(1)} ${p[1].toFixed(1)} ${m[0].toFixed(1)} ${m[1].toFixed(1)}`
  }
  return d + 'Z'
}

/**
 * Curvas de nivel topográficas, como en un mapa del territorio.
 * Textura de fondo: hereda currentColor con trazo muy fino. Siempre decorativa.
 */
export function TopoPattern({ rings = 9, seed = 1.3, className }: TopoPatternProps) {
  const paths = useMemo(
    () => Array.from({ length: rings }, (_, i) => contour(18 + i * 16, seed + i * 0.22, 200, 200)),
    [rings, seed],
  )
  return (
    <svg
      viewBox="0 0 400 400"
      fill="none"
      preserveAspectRatio="xMidYMid slice"
      aria-hidden="true"
      className={cn('pointer-events-none', className)}
    >
      {paths.map((d, i) => (
        <path
          key={i}
          d={d}
          stroke="currentColor"
          strokeWidth={i % 4 === 3 ? 1.1 : 0.6}
          vectorEffect="non-scaling-stroke"
        />
      ))}
    </svg>
  )
}
