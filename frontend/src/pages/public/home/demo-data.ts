import type { PhotoKey } from '@/assets/images/photos'

/*
 * ⚠ DATOS DE EJEMPLO para la landing.
 * Historias, campañas y cifras inventadas para mostrar el diseño.
 * Se reemplazarán por datos de la API (módulos 1 y 3). Cada sección que los usa
 * muestra el distintivo <SampleDataBadge/>.
 */

export interface DemoOrg {
  id: number
  nombre: string
  zona: string
  enfoque: string
  especies: string[]
  piloto?: boolean
}

export const demoOrgs: DemoOrg[] = [
  {
    id: 1,
    nombre: 'Refugio piloto (ejemplo)',
    zona: 'Área metropolitana de Santa Cruz',
    enfoque:
      'Recibe fauna rescatada del tráfico y de la tenencia ilegal, la rehabilita y coordina liberaciones con las autoridades.',
    especies: ['Aves', 'Primates', 'Reptiles', 'Mamíferos medianos'],
    piloto: true,
  },
]

export interface DemoStory {
  id: number
  photo: PhotoKey
  etapa: 'Rescate' | 'Rehabilitación' | 'Liberación'
  titulo: string
  resumen: string
  zona: string
  fecha: string
}

export const demoStories: DemoStory[] = [
  {
    id: 1,
    photo: 'paraba',
    etapa: 'Liberación',
    titulo: 'Siete parabas vuelven a volar juntas',
    resumen:
      'Llegaron decomisadas en cajas de cartón, sin poder abrir las alas. Ocho meses de aviario, vuelo asistido y dieta silvestre después, el grupo salió al monte en una misma mañana.',
    zona: 'Valles cruceños',
    fecha: 'Octubre 2026',
  },
  {
    id: 2,
    photo: 'tapir',
    etapa: 'Rehabilitación',
    titulo: 'Kiri aprende a buscar su propio alimento',
    resumen:
      'Una cría de tapir encontrada sola tras un chaqueo. Ahora pasa los días en un recinto con río y vegetación nativa.',
    zona: 'Chiquitanía',
    fecha: 'Septiembre 2026',
  },
  {
    id: 3,
    photo: 'oso-bandera',
    etapa: 'Rescate',
    titulo: 'Un oso bandera a orillas de la carretera',
    resumen:
      'Vecinos reportaron un adulto desorientado. El equipo lo evaluó en el lugar y lo trasladó para descartar lesiones.',
    zona: 'Norte integrado',
    fecha: 'Agosto 2026',
  },
]

export interface DemoCampaign {
  id: number
  tipo: 'Concientización' | 'Recolección de recursos'
  titulo: string
  descripcion: string
  desde: string
  hasta: string
  necesidades?: string[]
}

export const demoCampaigns: DemoCampaign[] = [
  {
    id: 1,
    tipo: 'Concientización',
    titulo: 'Fauna no es mascota',
    descripcion:
      'Detrás de cada loro en una jaula hay un nido saqueado. Material para colegios y redes sobre por qué no comprar animales silvestres.',
    desde: '1 nov 2026',
    hasta: '31 dic 2026',
  },
  {
    id: 2,
    tipo: 'Recolección de recursos',
    titulo: 'Despensa para la temporada de lluvias',
    descripcion:
      'Las crías llegan en mayor número entre diciembre y marzo. El refugio necesita insumos que puedes llevar directamente.',
    desde: '15 nov 2026',
    hasta: '15 feb 2027',
    necesidades: ['Frutas de temporada', 'Mantas de algodón', 'Guantes de látex', 'Jeringas sin aguja'],
  },
]

export const demoImpact = [
  { valor: '312', texto: 'animales rescatados desde 2024' },
  { valor: '64%', texto: 'volvieron a su hábitat' },
  { valor: '1.180', texto: 'reportes de la ciudadanía' },
  { valor: '95', texto: 'voluntarios activos' },
]
