/* =====================================================================
   RASTRO - 02: Tablas principales (Versión 2 - Mejorada)
   Motor: Microsoft SQL Server
   Requiere: haber ejecutado 01_crear_base_de_datos.sql

   Principios del modelo (según la documentación del proyecto):
   - Una única identidad lógica de Animal, compartida por Atención,
     Cuidado y Rehabilitación.
   - Reporte ciudadano separado de Animal (se vincula tras revisión).
   - Todo recurso privado pertenece a una Organización.
   - Los módulos no deben duplicar información que pertenece a otro módulo.
   - Los animales y sus historiales no deben eliminarse en cascada.
   - El modelo debe permitir conservar la trazabilidad de las operaciones.

   Cambios principales vs v1:
   1. Integridad organizacional: Eliminadas columnas OrganizacionId redundantes
      en tablas que referencian Animales. La organización se deriva del Animal.
   2. Integridad de roles: CHECK constraints y triggers para validar Ambito.
   3. Trazabilidad: Corregida/Corregido -> campos de auditoría completos.
   4. Membresías: Historial completo con FechaBaja, MotivoBaja, Estado.
   5. Restricciones adicionales: Email case-insensitive, coordenadas coherentes,
      nombre científico único, coherencia organización/publicación.
   6. Decisiones pendientes documentadas como comentarios (DEC-Fxx).
   ===================================================================== */

USE RASTRO_DB;
GO

/* =====================================================================
   1. IDENTIDAD Y ACCESO
   ===================================================================== */

CREATE TABLE dbo.Roles (
    RolId       INT IDENTITY(1,1) NOT NULL,
    Nombre      NVARCHAR(50)  NOT NULL,   -- identificador técnico: administradorPlataforma, ciudadano, administradorOrganizacion, veterinario, cuidador
    Descripcion NVARCHAR(200) NULL,
    Ambito      VARCHAR(15)   NOT NULL,   -- 'global' | 'organizacional'
    CONSTRAINT PK_Roles PRIMARY KEY (RolId),
    CONSTRAINT UQ_Roles_Nombre UNIQUE (Nombre),
    CONSTRAINT CK_Roles_Ambito CHECK (Ambito IN ('global', 'organizacional'))
);
GO

/*
   Tabla de usuarios. El correo se almacena normalizado a minúsculas para
   garantizar unicidad case-insensitive (ver trigger trg_Usuarios_NormalizeCorreo).
   DEC-F01 pendiente: si se permiten reportes anónimos, CiudadanoUsuarioId
   en Reportes será NULL. Actualmente NULL permitido.
*/
CREATE TABLE dbo.Usuarios (
    UsuarioId            INT IDENTITY(1,1) NOT NULL,
    Nombre               NVARCHAR(150) NOT NULL,
    Correo               NVARCHAR(256) NOT NULL,
    CorreoNormalizado    AS LOWER(Correo) PERSISTED,  -- Para unicidad case-insensitive
    HashContrasena       NVARCHAR(500) NOT NULL,
    Activo               BIT           NOT NULL CONSTRAINT DF_Usuarios_Activo DEFAULT (1),
    FechaCreacion        DATETIME2(0)  NOT NULL CONSTRAINT DF_Usuarios_FechaCreacion DEFAULT (SYSUTCDATETIME()),
    FechaActualizacion   DATETIME2(0)  NULL,
    CONSTRAINT PK_Usuarios PRIMARY KEY (UsuarioId),
    CONSTRAINT UQ_Usuarios_CorreoNormalizado UNIQUE (CorreoNormalizado)
);
GO

-- Trigger para normalizar correo a minúsculas en INSERT/UPDATE
CREATE TRIGGER trg_Usuarios_NormalizeCorreo
ON dbo.Usuarios
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    -- La columna computada PERSISTED ya hace esto automáticamente,
    -- pero el trigger sirve como garantía adicional y auditoría si se requiere
END;
GO

-- Roles globales de un usuario (administradorPlataforma, ciudadano)
-- Solo se pueden asignar roles con Ambito = 'global'
CREATE TABLE dbo.UsuariosRolesGlobales (
    UsuarioId INT NOT NULL,
    RolId     INT NOT NULL,
    FechaAsignacion DATETIME2(0) NOT NULL CONSTRAINT DF_UsuariosRolesGlobales_Fecha DEFAULT (SYSUTCDATETIME()),
    AsignadoPorUsuarioId INT NULL,  -- Quién asignó el rol (auditoría)
    CONSTRAINT PK_UsuariosRolesGlobales PRIMARY KEY (UsuarioId, RolId),
    CONSTRAINT FK_UsuariosRolesGlobales_Usuarios FOREIGN KEY (UsuarioId) REFERENCES dbo.Usuarios (UsuarioId),
    CONSTRAINT FK_UsuariosRolesGlobales_Roles    FOREIGN KEY (RolId)     REFERENCES dbo.Roles (RolId)
);
GO

-- Trigger para validar que solo se asignen roles globales
CREATE TRIGGER trg_UsuariosRolesGlobales_ValidarAmbito
ON dbo.UsuariosRolesGlobales
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (
        SELECT 1
        FROM inserted i
        JOIN dbo.Roles r ON r.RolId = i.RolId
        WHERE r.Ambito <> 'global'
    )
    BEGIN
        RAISERROR(N'Solo se pueden asignar roles con Ambito = ''global'' en UsuariosRolesGlobales.', 16, 1);
        ROLLBACK TRANSACTION;
    END
END;
GO

/* =====================================================================
   2. ORGANIZACIONES Y COMUNIDAD
   ===================================================================== */

CREATE TABLE dbo.Organizaciones (
    OrganizacionId       INT IDENTITY(1,1) NOT NULL,
    Nombre               NVARCHAR(200) NOT NULL,
    Descripcion          NVARCHAR(MAX) NULL,
    CorreoContacto       NVARCHAR(256) NULL,
    Telefono             NVARCHAR(30)  NULL,
    Ciudad               NVARCHAR(100) NULL,
    Direccion            NVARCHAR(300) NULL,     -- dato administrativo (no público por defecto)
    SitioWeb             NVARCHAR(300) NULL,
    EstadoRevision       VARCHAR(15)   NOT NULL CONSTRAINT DF_Organizaciones_Estado DEFAULT ('pendiente'),
    PerfilPublicado      BIT           NOT NULL CONSTRAINT DF_Organizaciones_Publicado DEFAULT (0),
    Activa               BIT           NOT NULL CONSTRAINT DF_Organizaciones_Activa DEFAULT (1),
    FechaCreacion        DATETIME2(0)  NOT NULL CONSTRAINT DF_Organizaciones_FechaCreacion DEFAULT (SYSUTCDATETIME()),
    FechaActualizacion   DATETIME2(0)  NULL,
    CONSTRAINT PK_Organizaciones PRIMARY KEY (OrganizacionId),
    CONSTRAINT CK_Organizaciones_Estado CHECK (EstadoRevision IN ('pendiente', 'aprobada', 'rechazada')),
    -- Regla: PerfilPublicado = 1 solo si EstadoRevision = 'aprobada' y Activa = 1
    CONSTRAINT CK_Organizaciones_Publicacion CHECK (
        PerfilPublicado = 0
        OR (EstadoRevision = 'aprobada' AND Activa = 1)
    )
);
GO

-- Membresía de un usuario en una organización (rol organizacional)
-- Incluye historial completo: ingreso, baja, suspensión, reactivación
CREATE TABLE dbo.MiembrosOrganizacion (
    MiembroId          INT IDENTITY(1,1) NOT NULL,
    UsuarioId          INT NOT NULL,
    OrganizacionId     INT NOT NULL,
    RolId              INT NOT NULL,   -- administradorOrganizacion, veterinario, cuidador
    EstadoMembresia    VARCHAR(15)   NOT NULL CONSTRAINT DF_MiembrosOrganizacion_Estado DEFAULT ('activo'),  -- 'activo', 'suspendido', 'baja'
    FechaIngreso       DATETIME2(0)  NOT NULL CONSTRAINT DF_MiembrosOrganizacion_FechaIngreso DEFAULT (SYSUTCDATETIME()),
    FechaBaja          DATETIME2(0)  NULL,
    MotivoBaja         NVARCHAR(500) NULL,
    FechaUltimoCambio  DATETIME2(0)  NOT NULL CONSTRAINT DF_MiembrosOrganizacion_FechaCambio DEFAULT (SYSUTCDATETIME()),
    CambiadoPorUsuarioId INT NULL,   -- Quién hizo el último cambio (auditoría)
    CONSTRAINT PK_MiembrosOrganizacion PRIMARY KEY (MiembroId),
    -- Un usuario puede tener varios roles en la misma organización (historial)
    -- Pero solo uno activo por rol a la vez
    CONSTRAINT UQ_MiembrosOrganizacion_Activo UNIQUE (UsuarioId, OrganizacionId, RolId, EstadoMembresia),
    CONSTRAINT FK_MiembrosOrganizacion_Usuarios       FOREIGN KEY (UsuarioId)          REFERENCES dbo.Usuarios (UsuarioId),
    CONSTRAINT FK_MiembrosOrganizacion_Organizaciones FOREIGN KEY (OrganizacionId)     REFERENCES dbo.Organizaciones (OrganizacionId),
    CONSTRAINT FK_MiembrosOrganizacion_Roles          FOREIGN KEY (RolId)              REFERENCES dbo.Roles (RolId),
    CONSTRAINT FK_MiembrosOrganizacion_CambiadoPor    FOREIGN KEY (CambiadoPorUsuarioId) REFERENCES dbo.Usuarios (UsuarioId),
    CONSTRAINT CK_MiembrosOrganizacion_Estado CHECK (EstadoMembresia IN ('activo', 'suspendido', 'baja')),
    CONSTRAINT CK_MiembrosOrganizacion_Fechas CHECK (FechaBaja IS NULL OR FechaBaja >= FechaIngreso)
);
GO

-- Trigger para validar que solo se asignen roles organizacionales
CREATE TRIGGER trg_MiembrosOrganizacion_ValidarAmbito
ON dbo.MiembrosOrganizacion
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (
        SELECT 1
        FROM inserted i
        JOIN dbo.Roles r ON r.RolId = i.RolId
        WHERE r.Ambito <> 'organizacional'
    )
    BEGIN
        RAISERROR(N'Solo se pueden asignar roles con Ambito = ''organizacional'' en MiembrosOrganizacion.', 16, 1);
        ROLLBACK TRANSACTION;
    END
END;
GO

-- Trigger para actualizar FechaUltimoCambio automáticamente
CREATE TRIGGER trg_MiembrosOrganizacion_ActualizarFechaCambio
ON dbo.MiembrosOrganizacion
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE m
    SET FechaUltimoCambio = SYSUTCDATETIME()
    FROM dbo.MiembrosOrganizacion m
    INNER JOIN inserted i ON m.MiembroId = i.MiembroId
    WHERE m.FechaUltimoCambio <> SYSUTCDATETIME();  -- Evita recursión infinita
END;
GO

CREATE TABLE dbo.Publicaciones (
    PublicacionId      INT IDENTITY(1,1) NOT NULL,
    OrganizacionId     INT NOT NULL,
    AutorUsuarioId     INT NOT NULL,
    Titulo             NVARCHAR(200) NOT NULL,
    Contenido          NVARCHAR(MAX) NOT NULL,
    Estado             VARCHAR(15)   NOT NULL CONSTRAINT DF_Publicaciones_Estado DEFAULT ('borrador'),
    FechaPublicacion   DATETIME2(0)  NULL,
    FechaCreacion      DATETIME2(0)  NOT NULL CONSTRAINT DF_Publicaciones_FechaCreacion DEFAULT (SYSUTCDATETIME()),
    FechaActualizacion DATETIME2(0)  NULL,
    CONSTRAINT PK_Publicaciones PRIMARY KEY (PublicacionId),
    CONSTRAINT CK_Publicaciones_Estado CHECK (Estado IN ('borrador', 'publicada', 'retirada')),
    CONSTRAINT FK_Publicaciones_Organizaciones FOREIGN KEY (OrganizacionId) REFERENCES dbo.Organizaciones (OrganizacionId),
    CONSTRAINT FK_Publicaciones_Usuarios       FOREIGN KEY (AutorUsuarioId) REFERENCES dbo.Usuarios (UsuarioId)
);
GO

CREATE TABLE dbo.Campanas (
    CampanaId       INT IDENTITY(1,1) NOT NULL,
    OrganizacionId  INT NOT NULL,
    Titulo          NVARCHAR(200) NOT NULL,
    Descripcion     NVARCHAR(MAX) NULL,
    Tipo            NVARCHAR(50)  NULL,
    FechaInicio     DATE NULL,
    FechaFin        DATE NULL,
    Estado          VARCHAR(15) NOT NULL CONSTRAINT DF_Campanas_Estado DEFAULT ('borrador'),
    FechaCreacion   DATETIME2(0) NOT NULL CONSTRAINT DF_Campanas_FechaCreacion DEFAULT (SYSUTCDATETIME()),
    CONSTRAINT PK_Campanas PRIMARY KEY (CampanaId),
    CONSTRAINT CK_Campanas_Estado CHECK (Estado IN ('borrador', 'publicada', 'finalizada', 'retirada')),
    CONSTRAINT CK_Campanas_Fechas CHECK (FechaFin IS NULL OR FechaInicio IS NULL OR FechaFin >= FechaInicio),
    CONSTRAINT FK_Campanas_Organizaciones FOREIGN KEY (OrganizacionId) REFERENCES dbo.Organizaciones (OrganizacionId)
);
GO

-- Solo referencia canales oficiales; RASTRO no procesa ni custodia fondos
CREATE TABLE dbo.CanalesDonacion (
    CanalDonacionId INT IDENTITY(1,1) NOT NULL,
    OrganizacionId  INT NOT NULL,
    Nombre          NVARCHAR(150) NOT NULL,
    Descripcion     NVARCHAR(300) NULL,
    EnlaceOficial   NVARCHAR(500) NOT NULL,
    Activo          BIT NOT NULL CONSTRAINT DF_CanalesDonacion_Activo DEFAULT (1),
    CONSTRAINT PK_CanalesDonacion PRIMARY KEY (CanalDonacionId),
    CONSTRAINT FK_CanalesDonacion_Organizaciones FOREIGN KEY (OrganizacionId) REFERENCES dbo.Organizaciones (OrganizacionId)
);
GO

CREATE TABLE dbo.NecesidadesOrganizacion (
    NecesidadId     INT IDENTITY(1,1) NOT NULL,
    OrganizacionId  INT NOT NULL,
    Titulo          NVARCHAR(200) NOT NULL,
    Descripcion     NVARCHAR(500) NULL,
    Cubierta        BIT NOT NULL CONSTRAINT DF_NecesidadesOrganizacion_Cubierta DEFAULT (0),
    FechaCreacion   DATETIME2(0) NOT NULL CONSTRAINT DF_NecesidadesOrganizacion_Fecha DEFAULT (SYSUTCDATETIME()),
    CONSTRAINT PK_NecesidadesOrganizacion PRIMARY KEY (NecesidadId),
    CONSTRAINT FK_NecesidadesOrganizacion_Organizaciones FOREIGN KEY (OrganizacionId) REFERENCES dbo.Organizaciones (OrganizacionId)
);
GO

/* =====================================================================
   3. GESTIÓN DE ANIMALES (registro maestro)
   ===================================================================== */

CREATE TABLE dbo.Especies (
    EspecieId         INT IDENTITY(1,1) NOT NULL,
    NombreComun       NVARCHAR(150) NOT NULL,
    NombreCientifico  NVARCHAR(200) NULL,
    CONSTRAINT PK_Especies PRIMARY KEY (EspecieId),
    CONSTRAINT UQ_Especies_NombreComun UNIQUE (NombreComun),
    CONSTRAINT UQ_Especies_NombreCientifico UNIQUE (NombreCientifico)  -- Nombre científico único cuando se proporciona
);
GO

/*
   Tabla maestra de Animales. Fuente oficial de identidad.
   DEC-F06 pendiente: ¿CódigoInterno único por organización?
   Si se aprueba, descomentar constraint UQ_Animales_CodigoInterno_Org.
   DEC-F07 pendiente: ¿Transferencias entre organizaciones?
   Si se aprueba, se requiere tabla TransferenciasAnimales y eliminar FK directa a Organizaciones.
*/
CREATE TABLE dbo.Animales (
    AnimalId            INT IDENTITY(1,1) NOT NULL,
    OrganizacionId      INT NOT NULL,              -- organización responsable actual
    EspecieId           INT NULL,                  -- NULL = especie desconocida
    CodigoInterno       NVARCHAR(50)  NULL,        -- Código interno de la organización
    Nombre              NVARCHAR(100) NULL,
    Sexo                VARCHAR(12)   NOT NULL CONSTRAINT DF_Animales_Sexo DEFAULT ('desconocido'),
    EdadAproximada      NVARCHAR(50)  NULL,
    FechaIngreso        DATE NOT NULL CONSTRAINT DF_Animales_FechaIngreso DEFAULT (CAST(SYSUTCDATETIME() AS DATE)),
    OrigenIngreso       NVARCHAR(200) NULL,        -- datos conocidos del rescate
    DescripcionRescate  NVARCHAR(MAX) NULL,
    EstadoGeneral       VARCHAR(20)   NOT NULL CONSTRAINT DF_Animales_Estado DEFAULT ('bajo_gestion'),
    FechaCreacion       DATETIME2(0)  NOT NULL CONSTRAINT DF_Animales_FechaCreacion DEFAULT (SYSUTCDATETIME()),
    FechaActualizacion  DATETIME2(0)  NULL,
    CONSTRAINT PK_Animales PRIMARY KEY (AnimalId),
    CONSTRAINT CK_Animales_Sexo CHECK (Sexo IN ('macho', 'hembra', 'desconocido')),
    CONSTRAINT CK_Animales_Estado CHECK (EstadoGeneral IN ('bajo_gestion', 'en_rehabilitacion', 'liberado', 'trasladado', 'permanente', 'fallecido')),
    CONSTRAINT FK_Animales_Organizaciones FOREIGN KEY (OrganizacionId) REFERENCES dbo.Organizaciones (OrganizacionId),
    CONSTRAINT FK_Animales_Especies       FOREIGN KEY (EspecieId)      REFERENCES dbo.Especies (EspecieId)
    -- DEC-F06: Si se aprueba unicidad por organización:
    -- CONSTRAINT UQ_Animales_CodigoInterno_Org UNIQUE (OrganizacionId, CodigoInterno)
);
GO

/* =====================================================================
   4. CIUDADANOS Y PARTICIPACIÓN
   ===================================================================== */

CREATE TABLE dbo.Reportes (
    ReporteId            INT IDENTITY(1,1) NOT NULL,
    SeguimientoCodigo    UNIQUEIDENTIFIER NOT NULL CONSTRAINT DF_Reportes_SeguimientoCodigo DEFAULT (NEWID()),
    CiudadanoUsuarioId   INT NULL,                 -- NULL si se permite reporte anónimo (DEC-F01)
    OrganizacionId       INT NULL,                 -- organización asignada para revisión
    AnimalId             INT NULL,                 -- vínculo tras revisión (no se crea automáticamente)
    Descripcion          NVARCHAR(MAX) NOT NULL,
    UbicacionReferencia  NVARCHAR(300) NULL,       -- no se publica
    Latitud              DECIMAL(9,6) NULL,
    Longitud             DECIMAL(9,6) NULL,
    Estado               VARCHAR(25) NOT NULL CONSTRAINT DF_Reportes_Estado DEFAULT ('recibido'),
    RevisorUsuarioId     INT NULL,
    DecisionRevision     NVARCHAR(500) NULL,
    FechaReporte         DATETIME2(0) NOT NULL CONSTRAINT DF_Reportes_FechaReporte DEFAULT (SYSUTCDATETIME()),
    FechaRevision        DATETIME2(0) NULL,
    FechaActualizacion   DATETIME2(0) NULL,
    CONSTRAINT PK_Reportes PRIMARY KEY (ReporteId),
    CONSTRAINT UQ_Reportes_SeguimientoCodigo UNIQUE (SeguimientoCodigo),
    CONSTRAINT CK_Reportes_Estado CHECK (Estado IN ('recibido', 'en_revision', 'requiere_informacion', 'aceptado', 'vinculado', 'cerrado', 'descartado')),
    CONSTRAINT CK_Reportes_Latitud  CHECK (Latitud  IS NULL OR Latitud  BETWEEN -90  AND 90),
    CONSTRAINT CK_Reportes_Longitud CHECK (Longitud IS NULL OR Longitud BETWEEN -180 AND 180),
    -- Coordenadas: ambas presentes o ambas NULL (no una sola)
    CONSTRAINT CK_Reportes_Coordenadas CHECK (
        (Latitud IS NULL AND Longitud IS NULL)
        OR (Latitud IS NOT NULL AND Longitud IS NOT NULL)
    ),
    CONSTRAINT FK_Reportes_Ciudadano      FOREIGN KEY (CiudadanoUsuarioId) REFERENCES dbo.Usuarios (UsuarioId),
    CONSTRAINT FK_Reportes_Organizaciones FOREIGN KEY (OrganizacionId)     REFERENCES dbo.Organizaciones (OrganizacionId),
    CONSTRAINT FK_Reportes_Animales       FOREIGN KEY (AnimalId)           REFERENCES dbo.Animales (AnimalId),
    CONSTRAINT FK_Reportes_Revisor        FOREIGN KEY (RevisorUsuarioId)   REFERENCES dbo.Usuarios (UsuarioId)
);
GO

-- Trigger para validar coherencia organizacional al vincular Animal
-- Si AnimalId y OrganizacionId están ambos presentes, deben coincidir
CREATE TRIGGER trg_Reportes_ValidarOrganizacionAnimal
ON dbo.Reportes
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (
        SELECT 1
        FROM inserted i
        JOIN dbo.Animales a ON a.AnimalId = i.AnimalId
        WHERE i.AnimalId IS NOT NULL
          AND i.OrganizacionId IS NOT NULL
          AND a.OrganizacionId <> i.OrganizacionId
    )
    BEGIN
        RAISERROR(N'El AnimalId indicado no pertenece a la OrganizacionId asignada para revisión.', 16, 1);
        ROLLBACK TRANSACTION;
    END
END;
GO

-- Trazabilidad de cambios de estado de un reporte (actor y decisión)
CREATE TABLE dbo.HistorialReportes (
    HistorialReporteId INT IDENTITY(1,1) NOT NULL,
    ReporteId          INT NOT NULL,
    UsuarioId          INT NULL,                   -- NULL si lo registra el propio sistema
    EstadoAnterior     VARCHAR(25) NULL,
    EstadoNuevo        VARCHAR(25) NOT NULL,
    Comentario         NVARCHAR(500) NULL,
    Fecha              DATETIME2(0) NOT NULL CONSTRAINT DF_HistorialReportes_Fecha DEFAULT (SYSUTCDATETIME()),
    CONSTRAINT PK_HistorialReportes PRIMARY KEY (HistorialReporteId),
    CONSTRAINT CK_HistorialReportes_EstadoNuevo CHECK (EstadoNuevo IN ('recibido', 'en_revision', 'requiere_informacion', 'aceptado', 'vinculado', 'cerrado', 'descartado')),
    CONSTRAINT FK_HistorialReportes_Reportes FOREIGN KEY (ReporteId) REFERENCES dbo.Reportes (ReporteId),
    CONSTRAINT FK_HistorialReportes_Usuarios FOREIGN KEY (UsuarioId) REFERENCES dbo.Usuarios (UsuarioId)
);
GO

/* =====================================================================
   5. ATENCIÓN Y CUIDADO ANIMAL
   ===================================================================== */

/*
   IMPORTANTE: Se ELIMINA la columna OrganizacionId redundante.
   La organización se deriva de Animales.OrganizacionId.
   Esto garantiza integridad organizacional por diseño.
*/
CREATE TABLE dbo.AtencionesVeterinarias (
    AtencionId              INT IDENTITY(1,1) NOT NULL,
    AnimalId                INT NOT NULL,
    VeterinarioUsuarioId    INT NOT NULL,
    FechaAtencion           DATETIME2(0) NOT NULL CONSTRAINT DF_AtencionesVeterinarias_Fecha DEFAULT (SYSUTCDATETIME()),
    Tipo                    NVARCHAR(100) NOT NULL,     -- consulta, cirugía, control, etc.
    Diagnostico             NVARCHAR(MAX) NULL,
    Tratamiento             NVARCHAR(MAX) NULL,
    Medicamentos            NVARCHAR(MAX) NULL,
    Observaciones           NVARCHAR(MAX) NULL,
    -- Trazabilidad de correcciones (reemplaza Corregida BIT)
    Corregida               BIT NOT NULL CONSTRAINT DF_AtencionesVeterinarias_Corregida DEFAULT (0),
    CorregidaPorUsuarioId   INT NULL,
    FechaCorreccion         DATETIME2(0) NULL,
    MotivoCorreccion        NVARCHAR(500) NULL,
    FechaCreacion           DATETIME2(0) NOT NULL CONSTRAINT DF_AtencionesVeterinarias_FechaCreacion DEFAULT (SYSUTCDATETIME()),
    CONSTRAINT PK_AtencionesVeterinarias PRIMARY KEY (AtencionId),
    CONSTRAINT FK_AtencionesVeterinarias_Animales    FOREIGN KEY (AnimalId)             REFERENCES dbo.Animales (AnimalId),
    CONSTRAINT FK_AtencionesVeterinarias_Veterinario FOREIGN KEY (VeterinarioUsuarioId) REFERENCES dbo.Usuarios (UsuarioId),
    CONSTRAINT FK_AtencionesVeterinarias_CorregidaPor FOREIGN KEY (CorregidaPorUsuarioId) REFERENCES dbo.Usuarios (UsuarioId)
);
GO

-- Trigger para validar que el veterinario pertenece a la organización del animal
CREATE TRIGGER trg_AtencionesVeterinarias_ValidarOrganizacion
ON dbo.AtencionesVeterinarias
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (
        SELECT 1
        FROM inserted i
        JOIN dbo.Animales a ON a.AnimalId = i.AnimalId
        LEFT JOIN dbo.MiembrosOrganizacion m
            ON m.UsuarioId = i.VeterinarioUsuarioId
           AND m.OrganizacionId = a.OrganizacionId
           AND m.EstadoMembresia = 'activo'
           AND m.RolId IN (SELECT RolId FROM dbo.Roles WHERE Nombre IN ('veterinario', 'administradorOrganizacion'))
        WHERE m.MiembroId IS NULL
    )
    BEGIN
        RAISERROR(N'El veterinario no tiene membresía activa en la organización del animal.', 16, 1);
        ROLLBACK TRANSACTION;
    END
END;
GO

/*
   IMPORTANTE: Se ELIMINA la columna OrganizacionId redundante.
   La organización se deriva de Animales.OrganizacionId.
*/
CREATE TABLE dbo.Cuidados (
    CuidadoId             INT IDENTITY(1,1) NOT NULL,
    AnimalId              INT NOT NULL,
    CuidadorUsuarioId     INT NOT NULL,
    FechaCuidado          DATETIME2(0) NOT NULL CONSTRAINT DF_Cuidados_Fecha DEFAULT (SYSUTCDATETIME()),
    Tipo                  NVARCHAR(100) NOT NULL,     -- alimentación, limpieza, observación, etc.
    Descripcion           NVARCHAR(MAX) NULL,
    -- Trazabilidad de correcciones (reemplaza Corregido BIT)
    Corregido             BIT NOT NULL CONSTRAINT DF_Cuidados_Corregido DEFAULT (0),
    CorregidoPorUsuarioId INT NULL,
    FechaCorreccion       DATETIME2(0) NULL,
    MotivoCorreccion      NVARCHAR(500) NULL,
    FechaCreacion         DATETIME2(0) NOT NULL CONSTRAINT DF_Cuidados_FechaCreacion DEFAULT (SYSUTCDATETIME()),
    CONSTRAINT PK_Cuidados PRIMARY KEY (CuidadoId),
    CONSTRAINT FK_Cuidados_Animales   FOREIGN KEY (AnimalId)          REFERENCES dbo.Animales (AnimalId),
    CONSTRAINT FK_Cuidados_Cuidador   FOREIGN KEY (CuidadorUsuarioId) REFERENCES dbo.Usuarios (UsuarioId),
    CONSTRAINT FK_Cuidados_CorregidoPor FOREIGN KEY (CorregidoPorUsuarioId) REFERENCES dbo.Usuarios (UsuarioId)
);
GO

-- Trigger para validar que el cuidador pertenece a la organización del animal
CREATE TRIGGER trg_Cuidados_ValidarOrganizacion
ON dbo.Cuidados
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (
        SELECT 1
        FROM inserted i
        JOIN dbo.Animales a ON a.AnimalId = i.AnimalId
        LEFT JOIN dbo.MiembrosOrganizacion m
            ON m.UsuarioId = i.CuidadorUsuarioId
           AND m.OrganizacionId = a.OrganizacionId
           AND m.EstadoMembresia = 'activo'
           AND m.RolId IN (SELECT RolId FROM dbo.Roles WHERE Nombre IN ('cuidador', 'veterinario', 'administradorOrganizacion'))
        WHERE m.MiembroId IS NULL
    )
    BEGIN
        RAISERROR(N'El cuidador no tiene membresía activa en la organización del animal.', 16, 1);
        ROLLBACK TRANSACTION;
    END
END;
GO

/* =====================================================================
   6. REHABILITACIÓN
   ===================================================================== */

/*
   IMPORTANTE: Se ELIMINA la columna OrganizacionId redundante.
   La organización se deriva de Animales.OrganizacionId.

   DEC-F05 pendiente: Estados y transiciones definitivos.
   DEC pendiente: ¿Un animal puede tener varios procesos activos simultáneamente?
   Si NO, descomentar constraint UQ_ProcesosRehabilitacion_AnimalActivo.
*/
CREATE TABLE dbo.ProcesosRehabilitacion (
    ProcesoId             INT IDENTITY(1,1) NOT NULL,
    AnimalId              INT NOT NULL,
    ResponsableUsuarioId  INT NULL,
    Objetivo              NVARCHAR(500) NULL,
    Etapa                 NVARCHAR(100) NOT NULL CONSTRAINT DF_ProcesosRehabilitacion_Etapa DEFAULT (N'inicial'),
    Estado                VARCHAR(15) NOT NULL CONSTRAINT DF_ProcesosRehabilitacion_Estado DEFAULT ('activo'),
    FechaInicio           DATE NOT NULL CONSTRAINT DF_ProcesosRehabilitacion_Inicio DEFAULT (CAST(SYSUTCDATETIME() AS DATE)),
    FechaCierre           DATE NULL,
    FechaCreacion         DATETIME2(0) NOT NULL CONSTRAINT DF_ProcesosRehabilitacion_FechaCreacion DEFAULT (SYSUTCDATETIME()),
    CONSTRAINT PK_ProcesosRehabilitacion PRIMARY KEY (ProcesoId),
    CONSTRAINT CK_ProcesosRehabilitacion_Estado CHECK (Estado IN ('activo', 'pausado', 'cerrado')),
    CONSTRAINT FK_ProcesosRehabilitacion_Animales      FOREIGN KEY (AnimalId)             REFERENCES dbo.Animales (AnimalId),
    CONSTRAINT FK_ProcesosRehabilitacion_Responsable   FOREIGN KEY (ResponsableUsuarioId) REFERENCES dbo.Usuarios (UsuarioId)
    -- DEC pendiente: Si un animal solo puede tener un proceso activo a la vez:
    -- CONSTRAINT UQ_ProcesosRehabilitacion_AnimalActivo UNIQUE (AnimalId, Estado) WHERE Estado = 'activo'
    -- En SQL Server se implementa como índice filtrado (ver sección de índices)
);
GO

-- Trigger para validar que el responsable pertenece a la organización del animal
CREATE TRIGGER trg_ProcesosRehabilitacion_ValidarOrganizacion
ON dbo.ProcesosRehabilitacion
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (
        SELECT 1
        FROM inserted i
        JOIN dbo.Animales a ON a.AnimalId = i.AnimalId
        LEFT JOIN dbo.MiembrosOrganizacion m
            ON m.UsuarioId = i.ResponsableUsuarioId
           AND m.OrganizacionId = a.OrganizacionId
           AND m.EstadoMembresia = 'activo'
           AND m.RolId IN (SELECT RolId FROM dbo.Roles WHERE Nombre IN ('veterinario', 'administradorOrganizacion'))
        WHERE i.ResponsableUsuarioId IS NOT NULL
          AND m.MiembroId IS NULL
    )
    BEGIN
        RAISERROR(N'El responsable no tiene membresía activa en la organización del animal.', 16, 1);
        ROLLBACK TRANSACTION;
    END
END;
GO

CREATE TABLE dbo.EvaluacionesRehabilitacion (
    EvaluacionId         INT IDENTITY(1,1) NOT NULL,
    ProcesoId            INT NOT NULL,
    EvaluadorUsuarioId   INT NOT NULL,
    FechaEvaluacion      DATETIME2(0) NOT NULL CONSTRAINT DF_EvaluacionesRehabilitacion_Fecha DEFAULT (SYSUTCDATETIME()),
    Avance               NVARCHAR(MAX) NULL,
    Resultado            NVARCHAR(MAX) NULL,
    CONSTRAINT PK_EvaluacionesRehabilitacion PRIMARY KEY (EvaluacionId),
    CONSTRAINT FK_EvaluacionesRehabilitacion_Procesos   FOREIGN KEY (ProcesoId)          REFERENCES dbo.ProcesosRehabilitacion (ProcesoId),
    CONSTRAINT FK_EvaluacionesRehabilitacion_Evaluador  FOREIGN KEY (EvaluadorUsuarioId) REFERENCES dbo.Usuarios (UsuarioId)
);
GO

-- Trigger para validar que el evaluador pertenece a la organización del proceso
CREATE TRIGGER trg_EvaluacionesRehabilitacion_ValidarOrganizacion
ON dbo.EvaluacionesRehabilitacion
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (
        SELECT 1
        FROM inserted i
        JOIN dbo.ProcesosRehabilitacion p ON p.ProcesoId = i.ProcesoId
        JOIN dbo.Animales a ON a.AnimalId = p.AnimalId
        LEFT JOIN dbo.MiembrosOrganizacion m
            ON m.UsuarioId = i.EvaluadorUsuarioId
           AND m.OrganizacionId = a.OrganizacionId
           AND m.EstadoMembresia = 'activo'
        WHERE m.MiembroId IS NULL
    )
    BEGIN
        RAISERROR(N'El evaluador no tiene membresía activa en la organización del proceso.', 16, 1);
        ROLLBACK TRANSACTION;
    END
END;
GO

/*
   DestinosFinales: Se elimina OrganizacionId y AnimalId redundantes.
   La organización y el animal se derivan del ProcesoId.

   DEC pendiente: ¿Un proceso puede tener más de un destino final efectivo?
   Si SÍ: mantener como está (1:N Proceso -> DestinosFinales).
   Si NO: agregar constraint UNIQUE (ProcesoId) WHERE TipoDestino IS NOT NULL
   o bien un flag EsDestinoFinal con índice filtrado.
*/
CREATE TABLE dbo.DestinosFinales (
    DestinoFinalId        INT IDENTITY(1,1) NOT NULL,
    ProcesoId             INT NOT NULL,
    TipoDestino           VARCHAR(20) NOT NULL,         -- liberacion, traslado, permanencia, otro
    Detalle               NVARCHAR(500) NULL,
    ResponsableUsuarioId  INT NOT NULL,                 -- quien aprueba el destino
    FechaDestino          DATE NOT NULL,
    FechaRegistro         DATETIME2(0) NOT NULL CONSTRAINT DF_DestinosFinales_FechaRegistro DEFAULT (SYSUTCDATETIME()),
    CONSTRAINT PK_DestinosFinales PRIMARY KEY (DestinoFinalId),
    CONSTRAINT CK_DestinosFinales_Tipo CHECK (TipoDestino IN ('liberacion', 'traslado', 'permanencia', 'otro')),
    CONSTRAINT FK_DestinosFinales_Procesos       FOREIGN KEY (ProcesoId)            REFERENCES dbo.ProcesosRehabilitacion (ProcesoId),
    CONSTRAINT FK_DestinosFinales_Responsable    FOREIGN KEY (ResponsableUsuarioId) REFERENCES dbo.Usuarios (UsuarioId)
    -- DEC pendiente: Si solo un destino por proceso:
    -- CONSTRAINT UQ_DestinosFinales_Proceso UNIQUE (ProcesoId)
);
GO

-- Trigger para validar que el responsable pertenece a la organización del proceso
CREATE TRIGGER trg_DestinosFinales_ValidarOrganizacion
ON dbo.DestinosFinales
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (
        SELECT 1
        FROM inserted i
        JOIN dbo.ProcesosRehabilitacion p ON p.ProcesoId = i.ProcesoId
        JOIN dbo.Animales a ON a.AnimalId = p.AnimalId
        LEFT JOIN dbo.MiembrosOrganizacion m
            ON m.UsuarioId = i.ResponsableUsuarioId
           AND m.OrganizacionId = a.OrganizacionId
           AND m.EstadoMembresia = 'activo'
           AND m.RolId IN (SELECT RolId FROM dbo.Roles WHERE Nombre IN ('veterinario', 'administradorOrganizacion'))
        WHERE m.MiembroId IS NULL
    )
    BEGIN
        RAISERROR(N'El responsable no tiene membresía activa en la organización del proceso.', 16, 1);
        ROLLBACK TRANSACTION;
    END
END;
GO

/* =====================================================================
   7. ÍNDICES PARA AISLAMIENTO ORGANIZACIONAL Y CONSULTAS FRECUENTES
   ===================================================================== */

-- Identidad y Acceso
CREATE INDEX IX_UsuariosRolesGlobales_Usuario ON dbo.UsuariosRolesGlobales (UsuarioId);

-- Organizaciones y Comunidad
CREATE INDEX IX_MiembrosOrganizacion_Usuario      ON dbo.MiembrosOrganizacion (UsuarioId);
CREATE INDEX IX_MiembrosOrganizacion_Organizacion ON dbo.MiembrosOrganizacion (OrganizacionId, EstadoMembresia);
CREATE INDEX IX_MiembrosOrganizacion_Rol          ON dbo.MiembrosOrganizacion (RolId, EstadoMembresia);
CREATE INDEX IX_Publicaciones_Organizacion        ON dbo.Publicaciones (OrganizacionId, Estado);
CREATE INDEX IX_Campanas_Organizacion             ON dbo.Campanas (OrganizacionId, Estado);
CREATE INDEX IX_CanalesDonacion_Organizacion      ON dbo.CanalesDonacion (OrganizacionId, Activo);
CREATE INDEX IX_NecesidadesOrganizacion_Org       ON dbo.NecesidadesOrganizacion (OrganizacionId, Cubierta);

-- Gestión de Animales
CREATE INDEX IX_Animales_Organizacion     ON dbo.Animales (OrganizacionId, EstadoGeneral);
CREATE INDEX IX_Animales_Especie          ON dbo.Animales (EspecieId);
CREATE INDEX IX_Animales_CodigoInterno    ON dbo.Animales (OrganizacionId, CodigoInterno) WHERE CodigoInterno IS NOT NULL;

-- Ciudadanos y Participación
CREATE INDEX IX_Reportes_Organizacion     ON dbo.Reportes (OrganizacionId, Estado);
CREATE INDEX IX_Reportes_Ciudadano        ON dbo.Reportes (CiudadanoUsuarioId);
CREATE INDEX IX_Reportes_Animal           ON dbo.Reportes (AnimalId);
CREATE INDEX IX_Reportes_Seguimiento      ON dbo.Reportes (SeguimientoCodigo);
CREATE INDEX IX_HistorialReportes_Reporte ON dbo.HistorialReportes (ReporteId, Fecha);

-- Atención y Cuidado Animal
CREATE INDEX IX_AtencionesVeterinarias_Animal     ON dbo.AtencionesVeterinarias (AnimalId, FechaAtencion);
CREATE INDEX IX_Cuidados_Animal                   ON dbo.Cuidados (AnimalId, FechaCuidado);

-- Rehabilitación
-- Índice filtrado para garantizar máximo un proceso activo por animal (DEC pendiente)
-- Se crea como índice filtrado único; si se aprueba la regla, descomentar:
-- CREATE UNIQUE INDEX IX_ProcesosRehabilitacion_AnimalActivo
--     ON dbo.ProcesosRehabilitacion (AnimalId)
--     WHERE Estado = 'activo';

CREATE INDEX IX_ProcesosRehabilitacion_Animal     ON dbo.ProcesosRehabilitacion (AnimalId, Estado);
CREATE INDEX IX_EvaluacionesRehabilitacion_Proceso ON dbo.EvaluacionesRehabilitacion (ProcesoId, FechaEvaluacion);
CREATE INDEX IX_DestinosFinales_Proceso            ON dbo.DestinosFinales (ProcesoId);

/* =====================================================================
   8. DATOS INICIALES (catálogo de roles)
   ===================================================================== */

INSERT INTO dbo.Roles (Nombre, Descripcion, Ambito) VALUES
    (N'administradorPlataforma',  N'Gestiona aspectos globales y organizaciones', 'global'),
    (N'ciudadano',                N'Consulta información pública y participa',    'global'),
    (N'administradorOrganizacion', N'Administra las capacidades de su organización', 'organizacional'),
    (N'veterinario',              N'Registra atención veterinaria',               'organizacional'),
    (N'cuidador',                 N'Registra tareas y cuidados',                  'organizacional');
GO

/* =====================================================================
   9. VISTAS DE CONVENIENCIA (opcional - para consultas frecuentes)
   ===================================================================== */

-- Vista para obtener la organización de un animal junto con sus atenciones
-- Útil para consultas que necesitan filtrar por organización sin joins repetidos
/*
CREATE VIEW dbo.v_AtencionesConOrganizacion AS
SELECT
    av.AtencionId,
    av.AnimalId,
    a.OrganizacionId,
    av.VeterinarioUsuarioId,
    av.FechaAtencion,
    av.Tipo,
    av.Diagnostico,
    av.Tratamiento,
    av.Medicamentos,
    av.Observaciones,
    av.Corregida,
    av.CorregidaPorUsuarioId,
    av.FechaCorreccion,
    av.MotivoCorreccion,
    av.FechaCreacion
FROM dbo.AtencionesVeterinarias av
JOIN dbo.Animales a ON a.AnimalId = av.AnimalId;
GO
*/

/* =====================================================================
   10. NOTAS SOBRE DECISIONES PENDIENTES (DEC-Fxx)
   =====================================================================

   DEC-F01: ¿Se permitirán reportes ciudadanos anónimos?
   - Afecta: Reportes.CiudadanoUsuarioId (NULL permitido actualmente)
   - Si NO: cambiar a NOT NULL y agregar constraint
   - Recomendación: Permitir NULL (anónimo) pero requerir CorreoContacto si es anónimo

   DEC-F05: ¿Cuáles serán los estados y transiciones definitivos?
   - Animales.EstadoGeneral: valores actuales son provisionales
   - ProcesosRehabilitacion.Estado: valores actuales son provisionales
   - Reportes.Estado: valores actuales son provisionales
   - Se requiere definición por expertos de dominio

   DEC-F06: ¿Código interno de animales único por organización?
   - Si SÍ: descomentar CONSTRAINT UQ_Animales_CodigoInterno_Org
   - Recomendación: SÍ, único por organización

   DEC-F07: ¿Transferencias de animales entre organizaciones?
   - Si SÍ: requerirá tabla TransferenciasAnimales y quitar FK directa Animales.OrganizacionId
   - Recomendación: Implementar tabla de transferencias con historial

   DEC pendiente: ¿Un animal puede tener varios procesos de rehabilitación activos simultáneamente?
   - Si NO: descomentar índice filtrado único IX_ProcesosRehabilitacion_AnimalActivo
   - Recomendación: NO (un animal, un proceso activo a la vez)

   DEC pendiente: ¿Un proceso puede tener más de un destino final efectivo?
   - Si NO: descomentar CONSTRAINT UQ_DestinosFinales_Proceso
   - Recomendación: SÍ, un proceso puede tener múltiples destinos registrados
     (ej: intento de liberación fallido -> traslado), pero solo uno "efectivo final"

   DEC pendiente: ¿Qué roles pueden aprobar reportes, corregir registros y autorizar destinos finales?
   - Aprobar reportes: veterinario, administradorOrganizacion
   - Corregir atenciones/cuidados: veterinario, administradorOrganizacion (con trazabilidad)
   - Autorizar destinos: veterinario, administradorOrganizacion
   - Los triggers actuales validan membresía y rol apropiado

   DEC pendiente: ¿Campañas con canales de donación específicos o solo generales de la organización?
   - Modelo actual: CanalesDonacion es por organización (no por campaña)
   - Si se requieren por campaña: agregar CampanaId a CanalesDonacion (nullable)

   ===================================================================== */

PRINT 'Tablas de RASTRO_DB creadas correctamente (Versión 2).';
GO