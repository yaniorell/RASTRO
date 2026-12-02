# Design system de RASTRO

Dirección visual: **Modern Nature-Tech**. Debe sentirse como una institución de
conservación seria, cercana y actual; no como una veterinaria comercial, una
tienda de mascotas ni un dashboard genérico.

**Concepto: «el rastro».** El elemento memorable es un **sendero de huellas**
(`FootprintTrail`). Aparece animado una sola vez en el hero, como separador en el
footer y como indicador de la ruta activa en el sidebar. La textura secundaria son
**curvas de nivel topográficas** (`TopoPattern`), que remiten al territorio. Todo lo
demás es sobrio: la personalidad se concentra en esos dos recursos.

Catálogo vivo: abre **`/dashboard/componentes`** con `npm run dev`.

---

## 1. Colores

Todos los colores viven en `src/styles/tokens.css`. **Nunca escribas un código hex
en un componente**: usa las clases de Tailwind que salen de los tokens
(`bg-primary`, `text-muted-foreground`…).

### Paleta de marca

| Token primitivo | Hex | Uso |
|---|---|---|
| `--bosque-700` | `#244C3B` | Verde bosque. Color principal, botones, títulos |
| `--salvia-500` | `#78977B` | Verde salvia. **Solo relleno/decoración** (no pasa contraste como texto) |
| `--marfil-100` | `#F5F3EA` | Marfil natural. Fondo general |
| `--arena-400` | `#D9B98C` | Arena. Acentos y rellenos (**no como texto** sobre claro) |
| `--carbon-900` | `#29342F` | Carbón vegetal. Texto principal |
| `--niebla-200` | `#E5EAE3` | Verde niebla. Superficies hundidas, fondos de chips |

Complementarios: `--oxido-600` (terracota óxido, peligro), `--rio-600` (azul río,
información), `--ambar-600` (advertencia).

### Tokens semánticos (los que usan los componentes)

| Clase Tailwind | Para qué |
|---|---|
| `bg-background` / `text-foreground` | Fondo y texto de la página |
| `bg-surface` | Tarjetas y paneles |
| `bg-surface-sunken` | Zonas hundidas |
| `bg-surface-inverse` / `text-on-inverse` | Bloques oscuros (sidebar, tarjeta de énfasis) |
| `text-muted-foreground` | Texto secundario |
| `bg-primary` / `text-primary-foreground` | Acción principal |
| `bg-secondary` | Acción secundaria |
| `bg-accent` / `bg-accent-soft` / `text-accent-text` | Acento arena |
| `text-leaf-text` | Verde salvia apto para texto |
| `danger`, `warning`, `info`, `success` (+ `-soft`) | Estados |
| `border-border` / `border-border-strong` | Bordes |
| `chart-1`, `chart-2` | Series de gráficos (orden fijo) |

### Contraste (WCAG 2.2 AA)

Medido sobre el marfil `#F5F3EA`:

| Color de texto | Contraste | ¿Apto para texto? |
|---|---|---|
| Carbón `#29342F` | 11.6:1 | Sí |
| Bosque `#244C3B` | 8.7:1 | Sí |
| Gris texto `#5A655F` | 5.5:1 | Sí |
| Salvia 700 `#4E6B52` | 5.3:1 | Sí |
| Arena 800 `#7A5A2E` | 5.7:1 | Sí |
| Salvia 500 `#78977B` | 2.9:1 | **No** (solo decoración) |
| Arena 400 `#D9B98C` | 1.7:1 | **No** (solo rellenos) |

Los colores de gráficos (`#2B7D55`, `#C0842A`) se validaron con el script de la
skill *dataviz*: croma ≥ 0.10, separación para daltonismo ΔE 9.8 y contraste ≥ 3:1.

## 2. Tipografía

| Familia | Uso | Pesos |
|---|---|---|
| **Manrope** (`font-display`) | Títulos, botones, cifras destacadas | 600–800 |
| **Inter** (`font-sans`, por defecto) | Texto, formularios, tablas, datos | 400–600 |

Escala (razón ~1.25):

| Clase | Tamaño | Uso |
|---|---|---|
| `text-display` | 72 px | Cifras y titulares excepcionales |
| `text-h1` | 44 px | Título de sección pública |
| `text-h2` | 32 px | Título de página del panel |
| `text-h3` | 22 px | Título de bloque o diálogo |
| `text-lg` | 18 px | Entradilla |
| `text-[0.9375rem]` | 15 px | Texto de interfaz |
| `text-sm` / `text-xs` | 14 / 12 px | Metadatos y etiquetas |

Reglas:
- Los títulos grandes llevan tracking negativo (ya incluido en la escala).
- Las cifras usan la clase `tabular` (números de ancho fijo).
- **Sin MAYÚSCULAS sostenidas** en etiquetas y sin destacar una sola palabra del titular con otro color.
- Líneas de texto de menos de ~80 caracteres (`max-w-xl` / `max-w-2xl`).

## 3. Espaciado y layout

Escala de Tailwind (múltiplos de 4 px). Valores habituales:

| Uso | Valor |
|---|---|
| Separación entre controles | `gap-2` / `gap-3` (8–12 px) |
| Relleno de tarjeta | `p-5` / `p-6` (20–24 px) |
| Separación entre bloques del panel | `gap-6` (24 px) |
| Separación entre secciones públicas | `py-20` / `lg:py-28` (80–112 px) |
| Contenedor público | `container-page` (máx. 1216 px) |
| Sidebar | 264 px (contraído: 76 px) |
| Barra superior | 64 px |

Puntos de quiebre: `sm` 640 px, `md` 768 px, `lg` 1024 px (aparece el sidebar fijo), `xl` 1280 px.

## 4. Bordes y radios

Los radios **cambian según la jerarquía** (no un mismo radio para todo):

| Token | Valor | Uso |
|---|---|---|
| `rounded-xs` | 4 px | Checkbox, chips pequeños |
| `rounded-sm` | 8 px | Inputs, botones |
| `rounded-md` | 12 px | Menús, avisos |
| `rounded-lg` | 20 px | Tarjetas |
| `rounded-xl` | 32 px | Bloques editoriales |

**Forma de hoja** (firma de la marca): dos esquinas redondeadas y dos casi rectas,
p. ej. `rounded-[10px_3px_10px_3px]`. Se usa en `Badge`, iconos destacados, el logo
y las fotos grandes (`rounded-[11rem_1.5rem_11rem_1.5rem]`).

## 5. Sombras

Tintadas en verde, no grises:

| Token | Uso |
|---|---|
| `shadow-xs` | Inputs, botones primarios |
| `shadow-sm` | Elementos ligeramente elevados |
| `shadow-md` | Menús, hover de tarjetas interactivas |
| `shadow-lg` | Diálogos, toasts, foto del hero |

## 6. Movimiento

| Token | Valor | Uso |
|---|---|---|
| `--duration-fast` | 120 ms | Cambios de color |
| `--duration-base` | 200 ms | Hover, foco |
| `--duration-slow` | 360 ms | Sidebar, diálogos, pestañas |
| `--ease-out` | `cubic-bezier(0.22, 1, 0.36, 1)` | Curva por defecto |

Reglas:
- **Un solo momento orquestado** por página (el hero). El resto del movimiento responde a una acción del usuario.
- `Reveal` hace aparecer las secciones una sola vez al hacer scroll, con un desplazamiento mínimo.
- Con `prefers-reduced-motion` todas las duraciones pasan a 0 y nada se anima (verificado).
- Nada se mueve en bucle salvo los indicadores de carga.

## 7. Componentes

### Base (`src/components/ui/`)

| Componente | Archivo | Notas |
|---|---|---|
| Button | `button.tsx` | Variantes `primary`, `secondary`, `outline`, `ghost`, `accent`, `danger`, `inverse`, `link`; tamaños `sm`, `md`, `lg`, `icon`; `loading`; `asChild` para envolver un `<Link>` |
| Input / Textarea | `input.tsx`, `textarea.tsx` | Estilos compartidos en `styles.ts` |
| Field | `field.tsx` | Etiqueta + ayuda + error enlazados por id. **Usa siempre Field en formularios** |
| Select | `select.tsx` | Radix; con Field usa la forma de función `{(control) => …}` |
| Checkbox | `checkbox.tsx` | Radix; acompáñalo de `<Label htmlFor>` |
| Label | `label.tsx` | |
| Dialog | `dialog.tsx` | Primitivas para diálogos a medida |
| Modal | `modal.tsx` | Atajo: título + descripción + contenido + pie |
| ConfirmDialog | `confirm-dialog.tsx` | Acciones importantes; `tone="danger"` para destructivas |
| DropdownMenu | `dropdown-menu.tsx` | `tone="danger"` en ítems destructivos |
| Tooltip | `tooltip.tsx` | Solo ayuda breve, nunca información esencial |
| Badge | `badge.tsx` | Forma de hoja; tonos `neutral`, `forest`, `leaf`, `sand`, `info`, `warning`, `danger`, `outline`; `dot` |
| Avatar | `avatar.tsx` | Iniciales si no hay foto |
| Card | `card.tsx` | `default`, `sunken`, `inverse` (máx. una por vista), `plain`; `interactive` |
| DataTable | `data-table.tsx` | Genérico `<T>`; orden por columna, paginación, carga; **en móvil se convierte en tarjetas** |
| Tabs | `tabs.tsx` | Navegación con flechas |
| Breadcrumb | `breadcrumb.tsx` | El panel ya genera los suyos automáticamente |
| Pagination | `pagination.tsx` | |
| SearchBar | `search-bar.tsx` | Botón para limpiar, pista de atajo |
| Notification / Toaster | `notification.tsx` | Aviso en página o toast con `toast({ title, tone })` desde `@/hooks/use-toast` |
| EmptyState | `empty-state.tsx` | Explica qué falta y ofrece la acción que lo resuelve |
| LoadingState / Spinner | `loading-state.tsx` | |
| Skeleton | `skeleton.tsx` | Usa el tamaño del contenido final |

### Identidad y estructura (`src/components/shared/`)

| Componente | Uso |
|---|---|
| `PageHeader` | Cabecera estándar de cada página del panel (título, descripción, acciones) |
| `PlaceholderPage` | Pantalla provisional de un módulo en desarrollo |
| `SampleDataBadge` | **Obligatorio** junto a cualquier dato de ejemplo |
| `FootprintTrail` | Sendero de huellas (con moderación) |
| `TopoPattern` | Curvas de nivel de fondo, siempre muy tenues |
| `PawPrint`, `Logo` | Huella y marca |
| `WildlifePhoto` | Foto de fauna con placeholder si el archivo no existe |
| `Reveal` | Aparición al hacer scroll (usa `as="li"` dentro de listas) |
| `NavigationProgress` | Barra de carga entre páginas (ya está en los layouts) |

## 8. Estados visuales

| Estado | Cómo se ve |
|---|---|
| Hover | Cambio de fondo o borde; tarjetas interactivas suben 2 px con `shadow-md` |
| Foco | Anillo de 2 px color `ring` con separación de 2 px (en el sidebar, arena). **Nunca lo quites** |
| Activo (presionado) | Botones bajan 1 px |
| Deshabilitado | Opacidad 50 %, sin interacción. Si la función no existe aún, añade la etiqueta «Próximamente» |
| Error | Borde `danger` + mensaje bajo el campo (lo hace `Field`) |
| Cargando | `Skeleton` si conoces la forma del contenido; `LoadingState` si no; `loading` en botones |
| Vacío | `EmptyState` con la acción que resuelve el vacío |
| Datos de ejemplo | `SampleDataBadge` |
| En desarrollo | `Badge tone="warning"` «En desarrollo» (lo pone `PlaceholderPage`) |

## 9. Reglas de uso

1. **Antes de crear un componente, búscalo en `/dashboard/componentes`.** Si falta algo general, propónlo para `components/ui/` en vez de crearlo dentro de tu módulo.
2. Sin códigos hex en componentes; sin colores fuera de los tokens.
3. Una acción principal (`variant="primary"`) por vista.
4. Los textos de botones dicen qué pasa: «Guardar cambios», «Eliminar campaña», no «Aceptar» ni «Enviar».
5. Errores claros y sin disculpas: qué pasó y cómo resolverlo.
6. Ningún botón aparenta funcionar sin acción: si no está implementado, se deshabilita con «Próximamente» o se explica en un aviso.
7. Todo dato ficticio lleva `SampleDataBadge`.
8. **Privacidad:** no mostrar ubicaciones exactas de animales vulnerables (solo zona general), ni fotos sensibles en el sitio público; la información veterinaria es privada.
9. Iconos de Lucide, con `aria-hidden="true"` si son decorativos y `aria-label` en botones que solo tienen icono.
10. Gráficos: un solo eje, leyenda si hay 2+ series, vista de tabla disponible, colores `chart-1`, `chart-2` en ese orden.
