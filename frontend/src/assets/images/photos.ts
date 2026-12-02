/*
 * Catálogo de fotografías de la landing.
 *
 * Para agregar una foto: guarda el archivo en esta carpeta con el nombre de la
 * clave (p. ej. jaguar.jpg o jaguar.webp) y completa su crédito abajo y en CREDITS.md.
 * Vite la detecta sola; si falta, <WildlifePhoto> muestra un placeholder ilustrado.
 */
const files = import.meta.glob<string>('./*.{jpg,jpeg,webp,avif,png}', {
  eager: true,
  query: '?url',
  import: 'default',
})

export type PhotoKey = 'jaguar' | 'paraba' | 'tapir' | 'oso-bandera' | 'voluntarios'

export interface PhotoInfo {
  /** Descripción para lectores de pantalla. */
  alt: string
  /** Nombre corto para el placeholder. */
  subject: string
  /** Crédito: "Autor / Fuente". Vacío hasta que se agregue la foto real. */
  credit?: string
}

export const PHOTOS: Record<PhotoKey, PhotoInfo> = {
  jaguar: {
    alt: 'Jaguar bebiendo agua a orillas de un río, entre la vegetación',
    subject: 'Jaguar',
  },
  paraba: {
    alt: 'Paraba frente roja posada en una rama',
    subject: 'Paraba frente roja',
  },
  tapir: {
    alt: 'Tapir amazónico caminando junto a un río',
    subject: 'Tapir amazónico',
  },
  'oso-bandera': {
    alt: 'Oso bandera caminando por un pastizal',
    subject: 'Oso bandera',
  },
  voluntarios: {
    alt: 'Personas voluntarias preparando alimento en un refugio',
    subject: 'Voluntariado',
  },
}

const fileName = (key: string) => new RegExp(`/${key}\\.(jpe?g|webp|avif|png)$`)

export function photoUrl(key: PhotoKey): string | undefined {
  const match = Object.entries(files).find(([path]) => fileName(key).test(path))
  return match?.[1]
}

/*
 * Solo en desarrollo: avisa si hay imágenes en esta carpeta que no coinciden con
 * ninguna clave (p. ej. "jaguar.jpg.jpg" por las extensiones ocultas de Windows).
 */
if (import.meta.env.DEV) {
  const keys = Object.keys(PHOTOS)
  for (const path of Object.keys(files)) {
    if (!keys.some((k) => fileName(k).test(path))) {
      console.warn(
        `[RASTRO] La imagen "${path}" no se usa: el nombre debe ser una de estas claves ` +
          `más su extensión: ${keys.join(', ')} (p. ej. jaguar.jpg). ` +
          '¿Quedó con una extensión doble como .jpg.jpg?',
      )
    }
  }
}
