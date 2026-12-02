/*
 * ⚠ DATOS DE EJEMPLO del panel general. Todo es inventado.
 * Cuando los módulos expongan sus endpoints, cada bloque leerá de su servicio.
 */

export interface Kpi {
  id: string
  label: string
  value: number
  /** Variación frente al mes anterior (unidades). */
  delta: number
  /** true si subir es bueno (p. ej. liberaciones), false si subir es malo (reportes sin revisar). */
  higherIsBetter: boolean
  hint: string
}

export const kpis: Kpi[] = [
  { id: 'cuidado', label: 'Animales bajo cuidado', value: 48, delta: 3, higherIsBetter: false, hint: 'En el refugio ahora' },
  { id: 'ingresos', label: 'Ingresos del mes', value: 9, delta: 2, higherIsBetter: false, hint: 'Noviembre 2026' },
  { id: 'reportes', label: 'Reportes por revisar', value: 6, delta: -4, higherIsBetter: false, hint: '2 con más de 24 h' },
  { id: 'liberaciones', label: 'Liberaciones del año', value: 14, delta: 3, higherIsBetter: true, hint: 'Desde enero' },
]

export interface MonthActivity {
  mes: string
  ingresos: number
  liberaciones: number
}

export const activity: MonthActivity[] = [
  { mes: 'Jun', ingresos: 6, liberaciones: 2 },
  { mes: 'Jul', ingresos: 11, liberaciones: 1 },
  { mes: 'Ago', ingresos: 14, liberaciones: 3 },
  { mes: 'Sep', ingresos: 8, liberaciones: 4 },
  { mes: 'Oct', ingresos: 7, liberaciones: 6 },
  { mes: 'Nov', ingresos: 9, liberaciones: 2 },
]

export const byState = [
  { estado: 'En tratamiento veterinario', cantidad: 12 },
  { estado: 'En rehabilitación', cantidad: 21 },
  { estado: 'Listo para liberación', cantidad: 6 },
  { estado: 'Cuidado permanente', cantidad: 9 },
]

export type AnimalState = 'Crítico' | 'Estable' | 'En rehabilitación' | 'Listo para liberación'

export const recentAnimals: { id: number; nombre: string; especie: string; estado: AnimalState; recinto: string }[] = [
  { id: 1, nombre: 'Kiri', especie: 'Tapir amazónico', estado: 'En rehabilitación', recinto: 'R-04 Río' },
  { id: 2, nombre: 'Sin nombre', especie: 'Paraba frente roja', estado: 'Crítico', recinto: 'Clínica 1' },
  { id: 3, nombre: 'Tunari', especie: 'Mono capuchino', estado: 'Estable', recinto: 'R-11 Bosque' },
  { id: 4, nombre: 'Sara', especie: 'Oso bandera', estado: 'Listo para liberación', recinto: 'R-02 Pampa' },
]

export const recentActivity = [
  { id: 1, who: 'Dra. Paola Rojas', what: 'registró un diagnóstico para', target: 'Paraba #P-118', when: 'Hace 25 min', kind: 'vet' },
  { id: 2, who: 'Equipo de rescate', what: 'ingresó un nuevo animal:', target: 'Tortuga de río', when: 'Hace 2 h', kind: 'ingreso' },
  { id: 3, who: 'Carlos Méndez', what: 'actualizó la dieta de', target: 'Kiri (tapir)', when: 'Hace 4 h', kind: 'cuidado' },
  { id: 4, who: 'Lucía Vaca', what: 'publicó la campaña', target: 'Fauna no es mascota', when: 'Ayer', kind: 'publicacion' },
  { id: 5, who: 'Equipo de liberación', what: 'completó la liberación de', target: '7 parabas', when: 'Hace 3 días', kind: 'liberacion' },
] as const

export const alerts = [
  { id: 1, tone: 'danger', text: 'Paraba #P-118 en estado crítico: revisión cada 6 h.' },
  { id: 2, tone: 'warning', text: '2 reportes ciudadanos llevan más de 24 h sin revisar.' },
] as const

export const initialTasks = [
  { id: 1, text: 'Control de peso de las crías de tortuga', due: 'Hoy, 16:00', done: false },
  { id: 2, text: 'Confirmar transporte para la liberación de «Sara»', due: 'Mañana', done: false },
  { id: 3, text: 'Revisar inventario de alimento para aves', due: 'Viernes', done: true },
  { id: 4, text: 'Aprobar texto de la publicación de diciembre', due: 'Viernes', done: false },
]
