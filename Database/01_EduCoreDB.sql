/* EduCore | Instalación o actualización no destructiva.
   Ejecutar en SSMS conectado a localhost\SQLEXPRESS.
   Conserva las 7 tablas originales y sus datos. Para una BD ajena al
   proyecto, no ejecutar sin revisar su esquema. Hacer respaldo antes.
*/
USE master;
GO
IF DB_ID(N'EduCoreDB') IS NULL
    EXEC(N'CREATE DATABASE EduCoreDB');
GO
USE EduCoreDB;
GO
SET XACT_ABORT ON;
BEGIN TRY
    BEGIN TRANSACTION;
    IF OBJECT_ID(N'dbo.Estudiantes', N'U') IS NULL
    CREATE TABLE dbo.Estudiantes (
        IdEstudiante INT IDENTITY(1,1) PRIMARY KEY,
        TipoDocumento NVARCHAR(20) NOT NULL,
        NumeroDocumento NVARCHAR(20) NOT NULL UNIQUE,
        Nombres NVARCHAR(60) NOT NULL,
        Apellidos NVARCHAR(60) NOT NULL,
        FechaNacimiento DATE NULL,
        Correo NVARCHAR(120) NULL,
        Telefono NVARCHAR(20) NULL,
        Estado BIT NOT NULL DEFAULT 1,
        FechaRegistro DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(),
        CONSTRAINT CK_Estudiantes_Nombres CHECK (LEN(LTRIM(RTRIM(Nombres))) > 0),
        CONSTRAINT CK_Estudiantes_Apellidos CHECK (LEN(LTRIM(RTRIM(Apellidos))) > 0)
    );

    IF OBJECT_ID(N'dbo.Docentes', N'U') IS NULL
    CREATE TABLE dbo.Docentes (
        IdDocente INT IDENTITY(1,1) PRIMARY KEY,
        TipoDocumento NVARCHAR(20) NOT NULL,
        NumeroDocumento NVARCHAR(20) NOT NULL UNIQUE,
        Nombres NVARCHAR(60) NOT NULL,
        Apellidos NVARCHAR(60) NOT NULL,
        Correo NVARCHAR(120) NULL,
        Telefono NVARCHAR(20) NULL,
        Especialidad NVARCHAR(80) NULL,
        Estado BIT NOT NULL DEFAULT 1,
        FechaRegistro DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(),
        CONSTRAINT CK_Docentes_Nombres CHECK (LEN(LTRIM(RTRIM(Nombres))) > 0),
        CONSTRAINT CK_Docentes_Apellidos CHECK (LEN(LTRIM(RTRIM(Apellidos))) > 0)
    );

    IF OBJECT_ID(N'dbo.Asignaturas', N'U') IS NULL
    CREATE TABLE dbo.Asignaturas (
        IdAsignatura INT IDENTITY(1,1) PRIMARY KEY,
        Codigo NVARCHAR(15) NOT NULL UNIQUE,
        Nombre NVARCHAR(100) NOT NULL,
        Descripcion NVARCHAR(250) NULL,
        IdDocente INT NOT NULL,
        Creditos TINYINT NOT NULL,
        Estado BIT NOT NULL DEFAULT 1,
        FechaRegistro DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(),
        CONSTRAINT FK_Asignaturas_Docentes FOREIGN KEY (IdDocente) REFERENCES dbo.Docentes(IdDocente),
        CONSTRAINT CK_Asignaturas_Creditos CHECK (Creditos BETWEEN 1 AND 10),
        CONSTRAINT CK_Asignaturas_Nombre CHECK (LEN(LTRIM(RTRIM(Nombre))) > 0)
    );

    IF OBJECT_ID(N'dbo.Periodos', N'U') IS NULL
    CREATE TABLE dbo.Periodos (
        IdPeriodo INT IDENTITY(1,1) PRIMARY KEY,
        Nombre NVARCHAR(50) NOT NULL,
        Anio SMALLINT NOT NULL,
        FechaInicio DATE NOT NULL,
        FechaFin DATE NOT NULL,
        Estado NVARCHAR(20) NOT NULL DEFAULT N'Planificado',
        FechaRegistro DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(),
        CONSTRAINT CK_Periodos_Estado CHECK (Estado IN (N'Planificado',N'En curso',N'Cerrado')),
        CONSTRAINT CK_Periodos_Fechas CHECK (FechaFin > FechaInicio),
        CONSTRAINT UQ_Periodos_Nombre_Anio UNIQUE (Nombre,Anio)
    );

    IF OBJECT_ID(N'dbo.Matriculas', N'U') IS NULL
    CREATE TABLE dbo.Matriculas (
        IdMatricula INT IDENTITY(1,1) PRIMARY KEY,
        IdEstudiante INT NOT NULL,
        IdAsignatura INT NOT NULL,
        IdPeriodo INT NOT NULL,
        FechaMatricula DATE NOT NULL DEFAULT CONVERT(DATE,SYSDATETIME()),
        EstadoMatricula NVARCHAR(20) NOT NULL DEFAULT N'Activa',
        CONSTRAINT FK_Matriculas_Estudiantes FOREIGN KEY (IdEstudiante) REFERENCES dbo.Estudiantes(IdEstudiante),
        CONSTRAINT FK_Matriculas_Asignaturas FOREIGN KEY (IdAsignatura) REFERENCES dbo.Asignaturas(IdAsignatura),
        CONSTRAINT FK_Matriculas_Periodos FOREIGN KEY (IdPeriodo) REFERENCES dbo.Periodos(IdPeriodo),
        CONSTRAINT UQ_Matriculas_Estudiante_Asignatura_Periodo UNIQUE (IdEstudiante,IdAsignatura,IdPeriodo),
        CONSTRAINT CK_Matriculas_Estado CHECK (EstadoMatricula IN (N'Pendiente',N'Activa',N'Cancelada',N'Finalizada'))
    );

    IF OBJECT_ID(N'dbo.Calificaciones', N'U') IS NULL
    CREATE TABLE dbo.Calificaciones (
        IdCalificacion INT IDENTITY(1,1) PRIMARY KEY,
        IdMatricula INT NOT NULL,
        NombreEvaluacion NVARCHAR(80) NOT NULL,
        Porcentaje DECIMAL(5,2) NOT NULL,
        Nota DECIMAL(4,2) NOT NULL,
        FechaEvaluacion DATE NOT NULL,
        FechaRegistro DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(),
        CONSTRAINT FK_Calificaciones_Matriculas FOREIGN KEY (IdMatricula) REFERENCES dbo.Matriculas(IdMatricula),
        CONSTRAINT CK_Calificaciones_Nota CHECK (Nota BETWEEN 0 AND 5),
        CONSTRAINT CK_Calificaciones_Porcentaje CHECK (Porcentaje > 0 AND Porcentaje <= 100),
        CONSTRAINT UQ_Calificaciones_Matricula_Evaluacion UNIQUE (IdMatricula,NombreEvaluacion),
        CONSTRAINT CK_Calificaciones_Nombre CHECK (LEN(LTRIM(RTRIM(NombreEvaluacion))) > 0)
    );

    IF OBJECT_ID(N'dbo.Usuarios', N'U') IS NULL
    CREATE TABLE dbo.Usuarios (
        IdUsuario INT IDENTITY(1,1) PRIMARY KEY,
        NombreUsuario NVARCHAR(50) NOT NULL,
        Correo NVARCHAR(120) NOT NULL,
        ContrasenaHash NVARCHAR(255) NOT NULL,
        Rol NVARCHAR(20) NOT NULL,
        IdEstudiante INT NULL,
        IdDocente INT NULL,
        Estado BIT NOT NULL DEFAULT 1,
        FechaRegistro DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(),
        CONSTRAINT UQ_Usuarios_NombreUsuario UNIQUE (NombreUsuario),
        CONSTRAINT UQ_Usuarios_Correo UNIQUE (Correo),
        CONSTRAINT FK_Usuarios_Estudiantes FOREIGN KEY (IdEstudiante) REFERENCES dbo.Estudiantes(IdEstudiante),
        CONSTRAINT FK_Usuarios_Docentes FOREIGN KEY (IdDocente) REFERENCES dbo.Docentes(IdDocente),
        CONSTRAINT CK_Usuarios_Rol CHECK (Rol IN (N'Administrador',N'Docente',N'Estudiante')),
        CONSTRAINT CK_Usuarios_Referencia CHECK (
            (Rol=N'Administrador' AND IdEstudiante IS NULL AND IdDocente IS NULL) OR
            (Rol=N'Estudiante' AND IdEstudiante IS NOT NULL AND IdDocente IS NULL) OR
            (Rol=N'Docente' AND IdEstudiante IS NULL AND IdDocente IS NOT NULL))
    );

    -- Únicamente se agregan los campos que faltan para el formulario existente.
    IF COL_LENGTH(N'dbo.Estudiantes',N'CodigoEstudiantil') IS NULL
        ALTER TABLE dbo.Estudiantes ADD CodigoEstudiantil NVARCHAR(30) NULL;
    IF COL_LENGTH(N'dbo.Estudiantes',N'Grado') IS NULL
        ALTER TABLE dbo.Estudiantes ADD Grado NVARCHAR(30) NOT NULL
          CONSTRAINT DF_Estudiantes_Grado DEFAULT N'Sin asignar';
    -- SQL dinámico fijo: permite usar la nueva columna en el mismo lote.
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID(N'dbo.Estudiantes') AND name=N'CodigoEstudiantil' AND is_nullable=1)
    EXEC(N'UPDATE dbo.Estudiantes
        SET CodigoEstudiantil = N''EST-'' + CONVERT(NVARCHAR(15), IdEstudiante)
        WHERE CodigoEstudiantil IS NULL;
        ALTER TABLE dbo.Estudiantes ALTER COLUMN CodigoEstudiantil NVARCHAR(30) NOT NULL;');

    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID(N'dbo.Estudiantes') AND name=N'UX_Estudiantes_Codigo')
        EXEC(N'CREATE UNIQUE INDEX UX_Estudiantes_Codigo ON dbo.Estudiantes(CodigoEstudiantil);');
    IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE parent_object_id=OBJECT_ID(N'dbo.Estudiantes') AND name=N'CK_Estudiantes_CodigoGrado')
        EXEC(N'ALTER TABLE dbo.Estudiantes ADD CONSTRAINT CK_Estudiantes_CodigoGrado CHECK (LEN(LTRIM(RTRIM(CodigoEstudiantil))) > 0 AND LEN(LTRIM(RTRIM(Grado))) > 0);');
    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID(N'dbo.Usuarios') AND name=N'UX_Usuarios_IdEstudiante')
        CREATE UNIQUE INDEX UX_Usuarios_IdEstudiante ON dbo.Usuarios(IdEstudiante) WHERE IdEstudiante IS NOT NULL;
    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID(N'dbo.Usuarios') AND name=N'UX_Usuarios_IdDocente')
        CREATE UNIQUE INDEX UX_Usuarios_IdDocente ON dbo.Usuarios(IdDocente) WHERE IdDocente IS NOT NULL;

    -- Índices para JOIN y filtros de los módulos.
    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID(N'dbo.Asignaturas') AND name=N'IX_Asignaturas_IdDocente')
        CREATE INDEX IX_Asignaturas_IdDocente ON dbo.Asignaturas(IdDocente);
    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID(N'dbo.Matriculas') AND name=N'IX_Matriculas_Periodo_Asignatura')
        CREATE INDEX IX_Matriculas_Periodo_Asignatura ON dbo.Matriculas(IdPeriodo,IdAsignatura);
    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID(N'dbo.Matriculas') AND name=N'IX_Matriculas_IdAsignatura')
        CREATE INDEX IX_Matriculas_IdAsignatura ON dbo.Matriculas(IdAsignatura);

    IF EXISTS (SELECT IdMatricula FROM dbo.Calificaciones GROUP BY IdMatricula HAVING SUM(Porcentaje)>100)
        THROW 51000,N'Existen calificaciones con porcentajes mayores al 100%. Revisar antes de integrar.',1;

    COMMIT;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    THROW;
END CATCH;
GO

-- Vistas para consultas: no almacenan datos duplicados.
CREATE OR ALTER VIEW dbo.vw_AsignaturasDetalle AS
SELECT A.IdAsignatura,A.Codigo,A.Nombre,A.Descripcion,A.IdDocente,
       CONCAT(D.Nombres,N' ',D.Apellidos) AS Docente,A.Creditos,A.Estado,
       CASE WHEN A.Estado=1 THEN N'Activa' ELSE N'Inactiva' END AS EstadoTexto
FROM dbo.Asignaturas A JOIN dbo.Docentes D ON D.IdDocente=A.IdDocente;
GO
CREATE OR ALTER VIEW dbo.vw_MatriculasDetalle AS
SELECT M.IdMatricula,M.IdEstudiante,M.IdAsignatura,M.IdPeriodo,
       E.NumeroDocumento,E.CodigoEstudiantil,
       CONCAT(E.Nombres,N' ',E.Apellidos) AS Estudiante,
       A.Nombre AS Asignatura,A.IdDocente,
       CONCAT(D.Nombres,N' ',D.Apellidos) AS Docente,
       P.Nombre AS Periodo,P.Anio,M.FechaMatricula,M.EstadoMatricula
FROM dbo.Matriculas M
JOIN dbo.Estudiantes E ON E.IdEstudiante=M.IdEstudiante
JOIN dbo.Asignaturas A ON A.IdAsignatura=M.IdAsignatura
JOIN dbo.Docentes D ON D.IdDocente=A.IdDocente
JOIN dbo.Periodos P ON P.IdPeriodo=M.IdPeriodo;
GO
CREATE OR ALTER VIEW dbo.vw_RendimientoAcademico AS
SELECT M.IdMatricula,M.IdEstudiante,M.IdAsignatura,M.IdPeriodo,
       M.Estudiante,M.Asignatura,M.Docente,M.Periodo,M.Anio,M.EstadoMatricula,
       COALESCE(S.PorcentajeEvaluado,0) AS PorcentajeEvaluado,
       CAST(COALESCE(S.NotaAcumulada,0) AS DECIMAL(4,2)) AS NotaAcumulada,
       CASE WHEN S.PorcentajeEvaluado=100 THEN CAST(S.NotaAcumulada AS DECIMAL(4,2)) END AS NotaDefinitiva
FROM dbo.vw_MatriculasDetalle M
LEFT JOIN (SELECT IdMatricula,SUM(Porcentaje) AS PorcentajeEvaluado,
                SUM(Nota*Porcentaje/100.0) AS NotaAcumulada
           FROM dbo.Calificaciones GROUP BY IdMatricula) S ON S.IdMatricula=M.IdMatricula;
GO

-- Asegura el máximo de 100% incluso si se escribe directamente desde SSMS.
-- Bloqueo por matrícula para serializar la comprobación; una transacción
-- concurrente puede producir un deadlock y deberá reintentarse.
CREATE OR ALTER TRIGGER dbo.TR_Calificaciones_PorcentajeTotal
ON dbo.Calificaciones AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Bloqueo INT;
    SELECT @Bloqueo=M.IdMatricula
    FROM dbo.Matriculas M WITH (UPDLOCK,HOLDLOCK)
    JOIN (SELECT DISTINCT IdMatricula FROM inserted) I ON I.IdMatricula=M.IdMatricula;
    IF EXISTS (
        SELECT C.IdMatricula FROM dbo.Calificaciones C WITH (UPDLOCK,HOLDLOCK)
        JOIN (SELECT DISTINCT IdMatricula FROM inserted) I ON I.IdMatricula=C.IdMatricula
        GROUP BY C.IdMatricula HAVING SUM(C.Porcentaje)>100
    )
        THROW 51001,N'El porcentaje total de una matrícula no puede superar el 100%.',1;
END;
GO

-- Nuevas matrículas o reactivaciones: validar entidades habilitadas.
-- No modifica las matrículas antiguas ni impide cancelarlas.
CREATE OR ALTER TRIGGER dbo.TR_Matriculas_ValidarAlta
ON dbo.Matriculas AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (
      SELECT 1 FROM inserted I
      LEFT JOIN deleted X ON X.IdMatricula=I.IdMatricula
      JOIN dbo.Estudiantes E ON E.IdEstudiante=I.IdEstudiante
      JOIN dbo.Asignaturas A ON A.IdAsignatura=I.IdAsignatura
      JOIN dbo.Docentes D ON D.IdDocente=A.IdDocente
      JOIN dbo.Periodos P ON P.IdPeriodo=I.IdPeriodo
      WHERE I.EstadoMatricula IN (N'Pendiente',N'Activa')
      AND (X.IdMatricula IS NULL OR X.IdEstudiante<>I.IdEstudiante
           OR X.IdAsignatura<>I.IdAsignatura OR X.IdPeriodo<>I.IdPeriodo
           OR X.EstadoMatricula<>I.EstadoMatricula)
      AND (E.Estado=0 OR A.Estado=0 OR D.Estado=0 OR P.Estado=N'Cerrado'
           OR (I.EstadoMatricula=N'Activa' AND P.Estado<>N'En curso'))
    )
       THROW 51002,N'Matrícula no válida: revisar estados de estudiante, materia, docente y periodo.',1;
END;
GO

SELECT DB_NAME() AS BaseDeDatos,COUNT(*) AS TablasPrincipales
FROM sys.tables WHERE schema_id=SCHEMA_ID(N'dbo')
 AND name IN (N'Estudiantes',N'Docentes',N'Asignaturas',N'Periodos',N'Matriculas',N'Calificaciones',N'Usuarios');
GO
