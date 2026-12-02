# Skills utilizadas

Registro de las *Skills* de Claude Code (paquetes de instrucciones especializadas)
consultadas al construir esta plantilla, de dónde salen y qué cambiaron en el
resultado. Solo se listan las que realmente estaban disponibles y se usaron.

---

## 1. frontend-design (Anthropic)

- **Fuente:** catálogo oficial de plugins de Claude Code, `claude-plugins-official/plugins/frontend-design`
  (mismo origen que <https://github.com/anthropics/skills>).
- **Instalación:** no se instaló; se leyó su `SKILL.md` completo desde el catálogo local.
- **Para qué:** dirección visual con identidad propia y evitar los rasgos típicos de una
  interfaz generada automáticamente.

**Cómo se aplicó**

| Recomendación de la skill | Qué se hizo en RASTRO |
|---|---|
| Basar el diseño en el tema real, no en una plantilla | El concepto «el rastro» (huellas) y las curvas topográficas salen del mundo del rescate de fauna y del territorio |
| Gastar la audacia en un solo elemento | El sendero de huellas es el único elemento protagonista; el resto es sobrio |
| Un solo momento de animación orquestada | Solo el hero tiene una secuencia (título → foto → huellas); el resto del movimiento responde a acciones |
| Evitar etiquetas en MAYÚSCULAS sobre cada título | Ninguna; los encabezados van solos |
| Numerar solo si el contenido es una secuencia | Solo el recorrido del animal (reporte → rescate → recuperación → liberación) lleva «Paso 1…4» |
| Evitar el «kit de tarjetas SaaS» (mismo radio y sombra en todo) | Radios por jerarquía (4 → 32 px), forma de hoja como firma, sombras tintadas en verde, composiciones editoriales asimétricas |
| Evitar separadores con punto medio, flechas «→» en botones | Retirados de textos y botones |
| Textos desde la perspectiva del usuario, voz activa, botones que dicen qué pasa | «Reportar un animal en peligro», «Registrar ingreso», «Eliminar registro» |
| Vacíos y errores como orientación | `EmptyState` propone la acción; los errores dicen qué pasó y cómo seguir |
| Piso de calidad: responsive, foco visible, movimiento reducido | Verificado en la Etapa 7 (0 desbordes en 24 combinaciones, foco visible en el recorrido con Tab, reduced-motion) |
| Revisar capturas del propio trabajo | Cada etapa se revisó con capturas de Edge headless; así se detectaron y corrigieron el hero de 5 líneas, el desborde de la grilla y la lista de «Participa» |

Nota: el brief del proyecto fija la paleta (fondo marfil, verdes, arena). La skill
indica que el brief tiene prioridad, así que se respetó tal cual.

## 2. dataviz (incluida en Claude Code)

- **Fuente:** skill integrada en Claude Code; incluye el script `scripts/validate_palette.js`.
- **Para qué:** gráficos del panel de demostración.

**Cómo se aplicó**

| Recomendación | Qué se hizo |
|---|---|
| Elegir la forma según el trabajo del dato | Indicadores → tarjetas con cifra (sin gráfico); ingresos vs. liberaciones → barras agrupadas; animales por estado → barras de un solo tono con valor escrito |
| Validar la paleta con el script, no a ojo | Los colores de marca fallaron el piso de croma (se ven grises); se ajustaron a `#2B7D55` / `#C0842A`, que pasan croma, daltonismo (ΔE 9.8) y contraste ≥ 3:1 |
| Un solo eje | Ambas series son conteos de animales: un eje |
| Leyenda con 2+ series y tooltip por defecto | Leyenda propia + tooltip con los valores |
| Vista de tabla | Botón «Ver tabla» en el gráfico |
| Marcas finas, extremos redondeados de 4 px, 2 px entre barras | `radius={[4,4,0,0]}`, `barGap={2}`, `maxBarSize={22}` |
| Texto con colores de texto, no de la serie | Valores y etiquetas en `foreground`/`muted-foreground` |

## 3. run (incluida en Claude Code)

- **Para qué:** levantar la app y verla funcionando, no solo compilarla.
- **Cómo se aplicó:** servidor de Vite + capturas con Microsoft Edge en modo headless.
  Como no había `chromium-cli`, la Etapa 7 usó el protocolo de depuración de Edge
  (DevTools Protocol) con un script de Node para emular 375 px, `prefers-reduced-motion`
  y navegación con Tab, sin instalar dependencias.

---

## Skills consideradas y no utilizadas

| Skill | Motivo |
|---|---|
| UI UX Pro Max (`nextlevelbuilder/ui-ux-pro-max-skill`) | De terceros; el grupo decidió no instalarla y usar solo la skill oficial |
| Auditoría automatizada con axe-core (no es una skill, sino una librería) | Requiere instalar una dependencia; queda como posible tarea futura |
