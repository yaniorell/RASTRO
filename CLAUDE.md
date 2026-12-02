# Contexto del proyecto

Proyecto integrador grupal de Base de Datos (5 integrantes). Plataforma web colaborativa que conecta refugios y organizaciones de rescate de fauna silvestre de Santa Cruz (Bolivia) con la ciudadanía. Tema de fondo: concientizar sobre la mala gestión de zoológicos y la caza furtiva. Nombre del proyecto: pendiente de elegir.

## Stack
- Base de datos: SQL Server (nombre provisional de la BD: `PlataformaFauna`).
- Backend: ASP.NET Core Web API (con Entity Framework Core). Activar CORS para el frontend.
- Frontend: React + TypeScript. Diseño: que se vea bonito y consistente en todos los módulos.
- Control de versiones: Git/GitHub con ramas `feature/...` y `develop`.

## Flujo de trabajo en Git
1. Un integrante crea la plantilla en `feature/plantilla-frontend`: sidebar y navegación, header, dashboard base, componentes reutilizables, formularios y tablas, colores/tipografías/estilos y configuración de rutas.
2. Se abre un Pull Request, el grupo lo revisa y se integra a `develop`.
3. Cada integrante trae la plantilla a su rama: `git switch feature/<modulo>`, `git pull origin feature/<modulo>`, `git merge origin/develop`.
4. Cada uno trabaja sobre la carpeta de su módulo y reutiliza los componentes compartidos.

Estructura del frontend:
```
frontend/
└── src/
    ├── components/ (layout/, ui/, shared/)
    ├── modules/ (organizaciones/, ciudadanos/, animales/, atencion-animal/, rehabilitacion/)
    ├── routes/
    ├── services/
    ├── hooks/
    ├── types/
    └── App.tsx
```
En el backend, organizar también por módulos (un controlador por módulo) para evitar choques.

## Módulos (uno por integrante)
1. Organizaciones y comunidad: registro y perfiles de organizaciones, publicaciones, novedades, campañas y gestión del contenido público.
2. Ciudadanos y participación: registro de ciudadanos, perfiles, reportes de animales en peligro, seguimiento de reportes, voluntarios.
3. Gestión de animales: animales ingresados, especies, datos de rescate, historial y estado.
4. Atención y cuidado animal: historial veterinario, diagnósticos, tratamientos, alimentación, recintos, asignación de cuidadores.
5. Rehabilitación, seguridad e integración: rehabilitación, liberaciones, traslados, destinos finales, roles y permisos, integración general y dashboard.

**Mi módulo: el 1 (Organizaciones y comunidad).**

## Reglas del planteamiento
- Tipos de usuario: administrador de plataforma, administrador de organización, veterinario, cuidador y ciudadano (una sola tabla `Usuario` con campo de rol; la hace otro integrante).
- Las organizaciones pasan por revisión antes de ser aliadas (estado: pendiente, aprobada, rechazada).
- Un reporte ciudadano no equivale automáticamente a un ingreso de animal; lo revisa personal autorizado.
- Información veterinaria y registros internos son privados.
- Fotos sensibles no se muestran libremente en el espacio público.
- Las ubicaciones exactas de animales vulnerables están protegidas (solo se muestra una zona general).
- Las donaciones se hacen por los canales oficiales de cada organización; la plataforma no administra fondos.
- Alcance inicial: una organización piloto, pero la BD debe soportar varias organizaciones (las tablas internas llevan `idOrganizacion`).

## Tablas de mi módulo (SQL Server)
Convención: claves `idNombreDeTabla`, columnas en camelCase, texto con `NVARCHAR`.

- `Organizacion`: idOrganizacion (IDENTITY, PK), nombre, descripcion, direccion, telefono, correo (UNIQUE), logoUrl, estadoRevision (pendiente/aprobada/rechazada, por defecto pendiente), fechaRegistro (por defecto SYSDATETIME()).
- `Publicacion`: idPublicacion, idOrganizacion (FK), idUsuario (FK a la tabla compartida `Usuario`), titulo, contenido, tipo, imagen, fechaPublicacion, estado (borrador/publicada).
- `Campana`: idCampana, idOrganizacion (FK), titulo, descripcion, tipo (concientización o recolección de recursos), fechaInicio, fechaFin, estado.
- `CanalDonacion`: idCanal, idOrganizacion (FK), tipo (cuenta, enlace o QR), detalle, activo.
- `Necesidad`: idNecesidad, idOrganizacion (FK), descripcion, prioridad, estado.

Estado: el script de `Organizacion` ya está escrito; faltan por crear `Publicacion`, `Campana`, `CanalDonacion` y `Necesidad`, y después sus endpoints en la API y sus pantallas en `modules/organizaciones/`.

## Cómo quiero que me ayudes
Enséñame paso a paso: explica cada concepto con partes del código, un paso a la vez y no todo de golpe, y sin dejarme tareas o ejercicios para hacer antes de continuar. Responde en español.
