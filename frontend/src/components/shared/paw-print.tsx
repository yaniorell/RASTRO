import type { SVGProps } from 'react'

/**
 * Huella de felino (almohadilla + 4 dedos), dibujada a mano en una caja de 24×24.
 * Hereda el color del texto (currentColor).
 */
export function PawPrint(props: SVGProps<SVGSVGElement>) {
  return (
    <svg viewBox="0 0 24 24" fill="currentColor" aria-hidden="true" {...props}>
      <path d="M12 12.6c-2.9 0-5.6 2.5-5.6 5.1 0 1.7 1.3 2.7 2.9 2.7 1 0 1.8-.5 2.7-.5s1.7.5 2.7.5c1.6 0 2.9-1 2.9-2.7 0-2.6-2.7-5.1-5.6-5.1Z" />
      <ellipse cx="5.2" cy="10.4" rx="1.9" ry="2.4" transform="rotate(-24 5.2 10.4)" />
      <ellipse cx="9.3" cy="6.2" rx="2" ry="2.6" transform="rotate(-8 9.3 6.2)" />
      <ellipse cx="14.7" cy="6.2" rx="2" ry="2.6" transform="rotate(8 14.7 6.2)" />
      <ellipse cx="18.8" cy="10.4" rx="1.9" ry="2.4" transform="rotate(24 18.8 10.4)" />
    </svg>
  )
}
