import { useMemo } from 'react'
import { motion, useReducedMotion } from 'motion/react'
import { cn } from '@/utils/cn'
import { PawPrint } from './paw-print'

type Point = [number, number]

interface FootprintTrailProps {
  /**
   * Curva cúbica de Bézier en coordenadas 0–100 (porcentaje del contenedor):
   * [inicio, control1, control2, fin].
   */
  curve?: [Point, Point, Point, Point]
  /** Número de huellas a lo largo de la curva. */
  steps?: number
  /** Tamaño de cada huella en px. */
  size?: number
  /** Separación lateral entre pata izquierda y derecha (en unidades 0–100). */
  stride?: number
  /** Anima la aparición huella a huella (una sola vez). */
  animate?: boolean
  /** Retraso inicial de la animación, en segundos. */
  delay?: number
  className?: string
}

/** Punto y tangente de una Bézier cúbica para t ∈ [0,1]. */
function bezier([p0, p1, p2, p3]: [Point, Point, Point, Point], t: number) {
  const u = 1 - t
  const x = u ** 3 * p0[0] + 3 * u ** 2 * t * p1[0] + 3 * u * t ** 2 * p2[0] + t ** 3 * p3[0]
  const y = u ** 3 * p0[1] + 3 * u ** 2 * t * p1[1] + 3 * u * t ** 2 * p2[1] + t ** 3 * p3[1]
  const dx = 3 * u ** 2 * (p1[0] - p0[0]) + 6 * u * t * (p2[0] - p1[0]) + 3 * t ** 2 * (p3[0] - p2[0])
  const dy = 3 * u ** 2 * (p1[1] - p0[1]) + 6 * u * t * (p2[1] - p1[1]) + 3 * t ** 2 * (p3[1] - p2[1])
  return { x, y, angle: (Math.atan2(dy, dx) * 180) / Math.PI }
}

/**
 * EL elemento firma de RASTRO: un sendero de huellas que recorre una curva.
 * Es decorativo (aria-hidden). Con prefers-reduced-motion aparece completo, sin animar.
 */
const DEFAULT_CURVE: [Point, Point, Point, Point] = [
  [0, 80],
  [30, 95],
  [55, 20],
  [100, 30],
]

export function FootprintTrail({
  curve = DEFAULT_CURVE,
  steps = 12,
  size = 22,
  stride = 2.2,
  animate = true,
  delay = 0,
  className,
}: FootprintTrailProps) {
  const reduceMotion = useReducedMotion()

  const prints = useMemo(
    () =>
      Array.from({ length: steps }, (_, i) => {
        const { x, y, angle } = bezier(curve, (i + 0.5) / steps)
        // Alterna pata izquierda/derecha desplazando perpendicularmente a la curva.
        const side = i % 2 === 0 ? -1 : 1
        const rad = ((angle + 90) * Math.PI) / 180
        return {
          x: x + Math.cos(rad) * stride * side,
          y: y + Math.sin(rad) * stride * side,
          rotate: angle + 90 + side * 6,
        }
      }),
    [curve, steps, stride],
  )

  const shouldAnimate = animate && !reduceMotion

  return (
    <div aria-hidden="true" className={cn('pointer-events-none relative', className)}>
      {prints.map((p, i) => (
        <motion.span
          key={i}
          className="absolute"
          style={{
            left: `${p.x}%`,
            top: `${p.y}%`,
            width: size,
            height: size,
            marginLeft: -size / 2,
            marginTop: -size / 2,
          }}
          initial={shouldAnimate ? { opacity: 0, scale: 0.6 } : false}
          animate={{ opacity: 1, scale: 1 }}
          transition={{ delay: delay + i * 0.11, duration: 0.35, ease: [0.22, 1, 0.36, 1] }}
        >
          <PawPrint className="size-full" style={{ transform: `rotate(${p.rotate}deg)` }} />
        </motion.span>
      ))}
    </div>
  )
}
