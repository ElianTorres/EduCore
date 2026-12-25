/* Contratos parametrizados para los módulos del integrante 2.
   Ejecutar después de 01. C# puede invocar con CommandType.StoredProcedure.
*/
USE EduCoreDB;
GO
CREATE OR ALTER PROCEDURE dbo.BuscarAsignaturas
 @Texto NVARCHAR(100)=N'', @IdDocente INT=NULL, @Estado BIT=NULL
AS
BEGIN
 SET NOCOUNT ON;
 SELECT IdAsignatura,Codigo,Nombre,Descripcion,IdDocente,Docente,Creditos,Estado,EstadoTexto
 FROM dbo.vw_AsignaturasDetalle
 WHERE (Nombre LIKE N'%'+@Texto+N'%' OR Codigo LIKE N'%'+@Texto+N'%')
 AND (@IdDocente IS NULL OR IdDocente=@IdDocente)
 AND (@Estado IS NULL OR Estado=@Estado)
 ORDER BY Nombre;
END;
GO
CREATE OR ALTER PROCEDURE dbo.GuardarAsignatura
 @Codigo NVARCHAR(15),@Nombre NVARCHAR(100),@IdDocente INT,@Creditos TINYINT,
 @Descripcion NVARCHAR(250)=NULL,@Estado BIT=1,@IdAsignatura INT=NULL
AS
BEGIN
 SET NOCOUNT ON;
 IF NULLIF(LTRIM(RTRIM(@Codigo)),N'') IS NULL OR NULLIF(LTRIM(RTRIM(@Nombre)),N'') IS NULL
   THROW 51010,N'Código y nombre son obligatorios.',1;
 IF @Estado=1 AND NOT EXISTS(SELECT 1 FROM dbo.Docentes WHERE IdDocente=@IdDocente AND Estado=1)
   THROW 51011,N'El docente debe estar activo.',1;
 IF @IdAsignatura IS NULL
 BEGIN
    INSERT dbo.Asignaturas(Codigo,Nombre,Descripcion,IdDocente,Creditos,Estado)
    VALUES(@Codigo,@Nombre,@Descripcion,@IdDocente,@Creditos,@Estado);
    SELECT CONVERT(INT,SCOPE_IDENTITY()) AS IdAsignatura;
 END
 ELSE
 BEGIN
    UPDATE dbo.Asignaturas SET Codigo=@Codigo,Nombre=@Nombre,Descripcion=@Descripcion,
       IdDocente=@IdDocente,Creditos=@Creditos,Estado=@Estado WHERE IdAsignatura=@IdAsignatura;
    IF @@ROWCOUNT=0 THROW 51012,N'Asignatura inexistente.',1;
    SELECT @IdAsignatura AS IdAsignatura;
 END;
END;
GO
CREATE OR ALTER PROCEDURE dbo.EliminarAsignatura @IdAsignatura INT
AS
BEGIN
 SET NOCOUNT ON;
 -- La FK impide eliminar asignaturas con matrículas. Para conservar historial, desactivar.
 DELETE dbo.Asignaturas WHERE IdAsignatura=@IdAsignatura;
 IF @@ROWCOUNT=0 THROW 51012,N'Asignatura inexistente.',1;
END;
GO
CREATE OR ALTER PROCEDURE dbo.BuscarMatriculas
 @IdEstudiante INT=NULL,@IdAsignatura INT=NULL,@IdPeriodo INT=NULL,@Estado NVARCHAR(20)=NULL
AS
BEGIN
 SET NOCOUNT ON;
 SELECT IdMatricula,IdEstudiante,IdAsignatura,IdPeriodo,NumeroDocumento,CodigoEstudiantil,
        Estudiante,Asignatura,Docente,Periodo,Anio,FechaMatricula,EstadoMatricula
 FROM dbo.vw_MatriculasDetalle
 WHERE (@IdEstudiante IS NULL OR IdEstudiante=@IdEstudiante)
 AND (@IdAsignatura IS NULL OR IdAsignatura=@IdAsignatura)
 AND (@IdPeriodo IS NULL OR IdPeriodo=@IdPeriodo)
 AND (@Estado IS NULL OR EstadoMatricula=@Estado)
 ORDER BY Estudiante,Asignatura;
END;
GO
CREATE OR ALTER PROCEDURE dbo.GuardarMatricula
 @IdEstudiante INT,@IdAsignatura INT,@IdPeriodo INT,
 @EstadoMatricula NVARCHAR(20)=N'Pendiente',@FechaMatricula DATE=NULL,@IdMatricula INT=NULL
AS
BEGIN
 SET NOCOUNT ON;
 IF @IdMatricula IS NULL
 BEGIN
    INSERT dbo.Matriculas(IdEstudiante,IdAsignatura,IdPeriodo,FechaMatricula,EstadoMatricula)
    VALUES(@IdEstudiante,@IdAsignatura,@IdPeriodo,COALESCE(@FechaMatricula,CONVERT(DATE,SYSDATETIME())),@EstadoMatricula);
    SELECT CONVERT(INT,SCOPE_IDENTITY()) AS IdMatricula;
 END
 ELSE
 BEGIN
    -- No cambiar la identidad académica de una matrícula con notas.
    IF EXISTS(SELECT 1 FROM dbo.Calificaciones WHERE IdMatricula=@IdMatricula)
       AND EXISTS(SELECT 1 FROM dbo.Matriculas WHERE IdMatricula=@IdMatricula
         AND (IdEstudiante<>@IdEstudiante OR IdAsignatura<>@IdAsignatura OR IdPeriodo<>@IdPeriodo))
       THROW 51013,N'No se puede cambiar estudiante, asignatura o periodo de una matrícula con notas.',1;
    UPDATE dbo.Matriculas SET IdEstudiante=@IdEstudiante,IdAsignatura=@IdAsignatura,IdPeriodo=@IdPeriodo,
      FechaMatricula=COALESCE(@FechaMatricula,FechaMatricula),EstadoMatricula=@EstadoMatricula
      WHERE IdMatricula=@IdMatricula;
    IF @@ROWCOUNT=0 THROW 51014,N'Matrícula inexistente.',1;
    SELECT @IdMatricula AS IdMatricula;
 END;
END;
GO
CREATE OR ALTER PROCEDURE dbo.EliminarMatricula @IdMatricula INT
AS
BEGIN
 SET NOCOUNT ON;
 -- La FK conserva las notas. Una matrícula con notas se debe cancelar.
 DELETE dbo.Matriculas WHERE IdMatricula=@IdMatricula;
 IF @@ROWCOUNT=0 THROW 51014,N'Matrícula inexistente.',1;
END;
GO
