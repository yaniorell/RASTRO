# PROMPT MAESTRO: DISEÑO Y ARQUITECTURA DE LA PLANTILLA FRONTEND

Actúa como un **Senior Frontend Engineer, Senior UI/UX Designer, Design Systems Architect y especialista en interfaces digitales de productos SaaS**.

Tu misión es diseñar e implementar la plantilla frontend principal de una plataforma web colaborativa dedicada al rescate, protección y conservación de animales silvestres.

No quiero una interfaz genérica, una plantilla administrativa convencional ni el típico dashboard generado automáticamente por IA. Quiero un producto digital con identidad visual propia, personalidad, detalles visuales cuidadosamente diseñados y una experiencia de usuario profesional.

El resultado debe tener calidad visual comparable a un SaaS moderno desarrollado por un equipo profesional de diseño y frontend.

---

# 1. CONTEXTO DEL PROYECTO

La plataforma conectará organizaciones dedicadas al rescate y protección de animales silvestres con ciudadanos interesados en contribuir a su conservación.

Existirán dos grandes experiencias:

**A. Plataforma pública**
- Presentación de la plataforma.
- Perfiles de organizaciones.
- Publicaciones e historias de rescate.
- Campañas de concientización.
- Participación ciudadana.

**B. Sistema privado de gestión**
- Administración de animales.
- Seguimiento de recuperación.
- Registros veterinarios.
- Alimentación y cuidados.
- Gestión de organizaciones.
- Gestión de usuarios y permisos.
- Reportes ciudadanos.

La primera versión debe contemplar una organización piloto, pero su arquitectura debe permitir incorporar múltiples organizaciones en el futuro.

IMPORTANTE: En esta etapa debes construir la plantilla general y la infraestructura frontend compartida. No desarrolles todos los módulos funcionales.

---

# 2. USO OBLIGATORIO DE SKILLS

Antes de comenzar a programar:

1. Examina las Skills disponibles en el entorno de Claude Code.
2. Identifica las Skills relacionadas con:
   - Frontend Design.
   - UI/UX Design.
   - Design Systems.
   - React Development.
   - Responsive Design.
   - Animations and Microinteractions.
   - Accessibility.
3. Si están disponibles, utiliza las Skills pertinentes.
4. Si alguna no está instalada, investiga su documentación oficial o repositorio de origen antes de incorporarla.
5. No instales Skills de fuentes desconocidas sin revisar su contenido.
6. Lee los archivos SKILL.md completos de las Skills que utilizarás.
7. Aplica realmente sus recomendaciones durante el desarrollo, no te limites a mencionarlas.

Considera especialmente:
- Anthropic Skills: https://github.com/anthropics/skills
- UI UX Pro Max: https://github.com/nextlevelbuilder/ui-ux-pro-max-skill

Puedes buscar otras herramientas especializadas si aportan valor real.

No inventes que utilizaste una Skill si no estaba disponible.

---

# 3. DIRECCIÓN ARTÍSTICA E IDENTIDAD VISUAL

Nombre provisional de la dirección visual:

**Modern Nature-Tech / Wildlife Conservation SaaS**

La interfaz debe transmitir:

- Protección de la naturaleza.
- Confianza institucional.
- Profesionalismo.
- Tecnología.
- Cercanía humana.
- Conservación de la biodiversidad.

No debe parecer:
- Una veterinaria comercial.
- Una tienda de mascotas.
- Una página infantil.
- Una plantilla administrativa genérica.
- Un dashboard corporativo sin personalidad.

## Paleta de colores

Utiliza como base:

- Verde bosque: #244C3B
- Verde salvia: #78977B
- Marfil natural: #F5F3EA
- Arena: #D9B98C
- Carbón vegetal: #29342F
- Verde niebla: #E5EAE3

Puedes introducir colores complementarios cuidadosamente seleccionados cuando aporten valor visual.

Establece variables CSS o tokens centralizados para todos los colores. No disperses códigos hexadecimales por los componentes.

## Tipografía

Combina:

- Manrope para títulos y encabezados.
- Inter para textos, formularios, tablas y datos.

Define jerarquías tipográficas consistentes.

## Personalidad visual

Quiero una combinación de:

- Minimalismo contemporáneo.
- Diseño editorial.
- Inspiración en revistas de naturaleza y conservación.
- Componentes modernos de SaaS.
- Fotografía de fauna silvestre.
- Ilustraciones y elementos gráficos orgánicos.
- Composiciones visuales asimétricas cuando tengan sentido.

---

# 4. DIFERENCIACIÓN VISUAL: EVITAR EL DISEÑO GENÉRICO

Esta sección es especialmente importante.

Quiero que la plataforma tenga detalles visuales que la hagan reconocible.

No te limites a utilizar tarjetas blancas, bordes redondeados y botones verdes.

Explora e incorpora, con criterio:

### Elementos gráficos
- Siluetas sutiles de animales.
- Ilustraciones botánicas.
- Texturas orgánicas muy discretas.
- Patrones inspirados en hojas, huellas y biodiversidad.
- Formas decorativas inspiradas en elementos naturales.
- Etiquetas visuales con identidad propia.
- Separadores editoriales.
- Fotografías con composiciones interesantes.

### Recursos visuales
- Imágenes de fauna silvestre de alta calidad.
- Composiciones fotográficas con superposiciones sutiles.
- Fondos con formas orgánicas.
- Iconografía consistente.
- Ilustraciones vectoriales cuando sean apropiadas.

No abuses de estos recursos. Deben complementar la interfaz y nunca dificultar su uso.

### Microinteracciones y animaciones

Incorpora animaciones que aporten personalidad:

- Transiciones suaves entre páginas.
- Animaciones de entrada de secciones.
- Hover interactivo en tarjetas.
- Botones con feedback visual.
- Animaciones sutiles en iconos.
- Transiciones del sidebar.
- Indicadores animados de carga.
- Skeleton loaders.
- Efectos de aparición progresiva.
- Pequeños movimientos decorativos en elementos naturales.

Puedes utilizar Framer Motion / Motion si resulta compatible con el proyecto.

Las animaciones deben tener propósito y respetar `prefers-reduced-motion`.

No quiero animaciones exageradas, elementos que se muevan constantemente ni efectos que perjudiquen el rendimiento.

---

# 5. EXPERIENCIAS VISUALES QUE DEBE CONTEMPLAR LA PLANTILLA

Construye una identidad compartida para dos entornos:

## A. Sitio público

Diseña una página de presentación que sirva como referencia visual para futuras páginas públicas.

Debe incluir:

- Navbar.
- Hero section con fotografía de fauna silvestre.
- Título principal con personalidad.
- Presentación de la misión.
- Sección de organizaciones destacadas.
- Historias de rescate.
- Campañas.
- Estadísticas de impacto.
- Llamados a la acción.
- Footer completo.

Debe parecer una plataforma real de conservación, no una landing page de una plantilla descargada.

## B. Sistema privado de gestión

Construye el layout administrativo principal.

Debe incluir:

- Sidebar.
- Navbar superior.
- Área de contenido.
- Breadcrumbs.
- Perfil del usuario.
- Notificaciones.
- Búsqueda global.
- Menú de organización activa.
- Área de contenido adaptable.

Diseña un dashboard de demostración con datos ficticios claramente identificables como datos de ejemplo.

Incluye:
- Tarjetas de indicadores.
- Gráficos de actividad.
- Resumen de animales bajo cuidado.
- Actividades recientes.
- Alertas y tareas pendientes.
- Accesos rápidos.

No desarrolles todavía la lógica real de estos módulos.

---

# 6. DESIGN SYSTEM Y COMPONENTES REUTILIZABLES

Crea un sistema de diseño consistente.

Prepara componentes compartidos:

- Button.
- Input.
- Select.
- Textarea.
- Checkbox.
- Modal.
- Dialog.
- Dropdown.
- Tooltip.
- Badge.
- Avatar.
- Card.
- DataTable.
- Tabs.
- Breadcrumb.
- Pagination.
- SearchBar.
- Notification.
- EmptyState.
- LoadingState.
- Skeleton.
- ConfirmDialog.

Utiliza shadcn/ui como base cuando sea conveniente, pero personaliza profundamente sus estilos para que no parezca una implementación predeterminada.

Los componentes deben ser reutilizables, accesibles y fáciles de mantener.

Evita duplicar componentes.

---

# 7. ARQUITECTURA FRONTEND

Utiliza la tecnología que el equipo haya definido previamente. No cambies arbitrariamente el stack.

Si no existe una configuración previa, consulta antes de elegirlo.

Organiza el proyecto para que diferentes integrantes puedan trabajar en módulos independientes.

Una estructura de referencia:

src/
├── assets/
│   ├── images/
│   ├── illustrations/
│   └── icons/
│
├── components/
│   ├── ui/
│   ├── shared/
│   └── layout/
│
├── layouts/
│   ├── PublicLayout.tsx
│   └── DashboardLayout.tsx
│
├── pages/
│   ├── public/
│   └── dashboard/
│
├── modules/
│   ├── animals/
│   ├── reports/
│   ├── organizations/
│   └── users/
│
├── routes/
├── hooks/
├── services/
├── types/
├── utils/
├── styles/
└── App.tsx

Puedes adaptar la estructura si existe una justificación técnica.

IMPORTANTE:

- Los módulos deben estar desacoplados.
- Cada módulo debe tener sus propios componentes, páginas, tipos y lógica.
- Los componentes globales deben permanecer centralizados.
- No coloques toda la lógica en App.tsx.
- No mezcles componentes de presentación con servicios de API.
- Define convenciones de nombres.
- Utiliza TypeScript correctamente.

---

# 8. PREPARACIÓN PARA EL TRABAJO COLABORATIVO EN GITHUB

La plantilla será utilizada por varios integrantes que trabajarán en ramas independientes.

Por lo tanto, debes dejar preparada una arquitectura que permita desarrollar módulos en paralelo.

Establece:

1. Rutas base para cada módulo.
2. Layouts compartidos.
3. Componentes reutilizables.
4. Sistema de navegación centralizado.
5. Convenciones para registrar nuevas rutas.
6. Convenciones para crear componentes.
7. Estructura para servicios de API.
8. Manejo centralizado de temas y estilos.
9. Tipos compartidos.
10. Documentación para nuevos integrantes.

Prepara páginas placeholder para los módulos futuros.

Por ejemplo:

- /dashboard/animals
- /dashboard/reports
- /dashboard/organizations
- /dashboard/users

Estas páginas deben mostrar una estructura visual coherente, pero no implementar todavía las funcionalidades completas.

IMPORTANTE:

No hagas que todos los módulos dependan de editar constantemente Sidebar.tsx, App.tsx o DashboardLayout.tsx.

Define un mecanismo sencillo y documentado para registrar rutas y elementos de navegación.

---

# 9. RESPONSIVE DESIGN Y ACCESIBILIDAD

La interfaz debe funcionar correctamente en:

- Desktop.
- Laptop.
- Tablet.
- Smartphone.

Implementa:

- Sidebar adaptable.
- Menú móvil.
- Tablas adaptables.
- Formularios accesibles.
- Estados de foco.
- Contrastes adecuados.
- Navegación por teclado.
- Etiquetas accesibles.
- Respeto a las preferencias de movimiento reducido.

Utiliza WCAG 2.2 AA como objetivo.

---

# 10. REGLAS DE CALIDAD

No quiero:

- Código improvisado.
- Componentes gigantes.
- Interfaces repetitivas.
- Diseños generados sin criterio.
- Datos ficticios presentados como reales.
- Dependencias innecesarias.
- Animaciones excesivas.
- Colores inconsistentes.
- Componentes duplicados.
- Errores de TypeScript.
- Botones que aparenten funcionar sin tener una acción definida.

Si una funcionalidad todavía no está implementada, debe identificarse como placeholder.

Prioriza calidad visual, mantenibilidad y facilidad de integración.

---

# 11. DOCUMENTACIÓN OBLIGATORIA

Al finalizar, crea:

**README.md**
- Descripción del proyecto.
- Tecnologías utilizadas.
- Instalación.
- Ejecución local.
- Estructura de carpetas.
- Scripts disponibles.

**DESIGN_SYSTEM.md**
- Paleta de colores.
- Tipografías.
- Escala de tamaños.
- Espaciados.
- Bordes.
- Sombras.
- Componentes.
- Estados visuales.
- Reglas de uso.

**CONTRIBUTING.md**
- Cómo crear una rama.
- Cómo desarrollar un módulo.
- Cómo utilizar los componentes compartidos.
- Cómo registrar nuevas rutas.
- Qué archivos no deberían modificarse sin coordinación.
- Flujo de Pull Requests.

**SKILLS_USED.md**
- Skills utilizadas.
- Fuente y documentación.
- Cómo se aplicaron.
- Qué recomendaciones aportaron.

---

# 12. FORMA DE TRABAJO

No comiences generando todo el código de golpe.

Trabaja por etapas:

**ETAPA 1:** Inspecciona el proyecto, las dependencias y las Skills disponibles.

**ETAPA 2:** Define la dirección artística y la arquitectura frontend.

**ETAPA 3:** Presenta una propuesta visual y justifica las decisiones importantes.

**ETAPA 4:** Implementa los tokens, componentes y layouts compartidos.

**ETAPA 5:** Construye la landing pública y el dashboard administrativo de demostración.

**ETAPA 6:** Prepara las rutas y placeholders para los módulos.

**ETAPA 7:** Verifica responsive, accesibilidad, TypeScript y funcionamiento.

**ETAPA 8:** Genera la documentación para que los demás integrantes puedan comenzar a trabajar.

Si necesitas tomar decisiones importantes que afecten la arquitectura o el stack, consulta antes de continuar.

---

# RESULTADO ESPERADO

Quiero una plantilla frontend profesional, visualmente distintiva, moderna y preparada para un equipo de desarrollo colaborativo.

La calidad visual debe ser suficientemente alta como para que el proyecto destaque en una demostración académica o presentación ante un jurado.

No busco una copia de otra plataforma.

Quiero una identidad visual original, coherente con la conservación de la fauna silvestre y con una arquitectura que permita que cada integrante desarrolle su módulo sin romper el trabajo de los demás.

**Piensa como diseñador de producto, arquitecto frontend y desarrollador senior, no como un generador automático de dashboards.**

---

# AJUSTES PARA ESTE PROYECTO (tienen prioridad sobre todo lo anterior)

- Stack: React + TypeScript con Vite. El backend es aparte (ASP.NET Core Web API); no lo toques.
- Nombre de la plataforma: RASTRO. Todos los textos de la interfaz en español.
- En modules/ usa la estructura de CLAUDE.md: organizaciones, ciudadanos, animales, atencion-animal y rehabilitacion (no animals/reports/organizations/users). Rutas: /dashboard/organizaciones, /dashboard/ciudadanos, /dashboard/animales, /dashboard/atencion-animal y /dashboard/rehabilitacion.
- Detente al terminar cada etapa y espera mi aprobación antes de pasar a la siguiente.
- No hagas git commit ni git push; los hago yo.
- Imágenes: usa placeholders o imágenes de licencia libre indicando su fuente.
- No instales Skills ni dependencias sin decirme antes cuáles y por qué.
