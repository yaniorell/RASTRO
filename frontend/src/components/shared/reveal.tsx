import type { ReactNode } from 'react'
import { motion, useReducedMotion } from 'motion/react'

interface RevealProps {
  children: ReactNode
  className?: string
  delay?: number
  /** Etiqueta HTML a renderizar. Usa 'li' dentro de listas para mantener HTML válido. */
  as?: 'div' | 'li' | 'article'
}

/**
 * Aparición progresiva al entrar en pantalla. Ocurre UNA sola vez, con un
 * desplazamiento mínimo; con prefers-reduced-motion el contenido aparece sin animar.
 */
export function Reveal({ children, className, delay = 0, as = 'div' }: RevealProps) {
  const reduce = useReducedMotion()
  const Tag = motion[as]
  return (
    <Tag
      className={className}
      initial={reduce ? false : { opacity: 0, y: 14 }}
      whileInView={{ opacity: 1, y: 0 }}
      viewport={{ once: true, amount: 0.15 }}
      transition={{ duration: 0.55, delay, ease: [0.22, 1, 0.36, 1] }}
    >
      {children}
    </Tag>
  )
}
