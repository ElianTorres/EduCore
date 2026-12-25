/* Consultas para mostrar en el ACA. Se pueden seleccionar por bloques.
   Solo la prueba de CRUD escribe temporalmente, y siempre revierte.
*/
USE EduCoreDB;
GO
-- Filtros con parámetros (ejemplo SQL; C# usa SqlParameter).
DECLARE @Texto NVARCHAR(100)=N'Mat';
SELECT IdAsignatura,Codigo,Nombre,Docente,Creditos,EstadoTexto
FROM dbo.vw_AsignaturasDetalle
WHERE Nombre LIKE N'%'+@Texto+N'%';
GO
SELECT IdMatricula,Estudiante,Asignatura,Docente,Periodo,Anio,EstadoMatricula
FROM dbo.vw_MatriculasDetalle ORDER BY Estudiante,Asignatura;
GO
SELECT Estudiante,Asignatura,PorcentajeEvaluado,NotaAcumulada,NotaDefinitiva
FROM dbo.vw_RendimientoAcademico ORDER BY Estudiante,Asignatura;
GO
SELECT name AS Relacion,OBJECT_NAME(parent_object_id) AS TablaOrigen,
    OBJECT_NAME(referenced_object_id) AS TablaDestino,is_disabled,is_not_trusted
FROM sys.foreign_keys WHERE OBJECT_SCHEMA_NAME(parent_object_id)=N'dbo';
GO
SELECT OBJECT_NAME(object_id) AS Tabla,name AS Indice
FROM sys.indexes
WHERE name IN(N'IX_Asignaturas_IdDocente',N'IX_Matriculas_Periodo_Asignatura',N'IX_Matriculas_IdAsignatura',N'UX_Estudiantes_Codigo');
GO
-- CRUD completo sin conservar datos de prueba: usar documento temporal único.
SET XACT_ABORT ON;
BEGIN TRY
    BEGIN TRAN;
    DECLARE @Doc NVARCHAR(20)=N'T'+LEFT(REPLACE(CONVERT(NVARCHAR(36),NEWID()),N'-',N''),19);
    DECLARE @Codigo NVARCHAR(30)=N'TEST-'+@Doc;
    INSERT dbo.Estudiantes(TipoDocumento,NumeroDocumento,Nombres,Apellidos,Correo,CodigoEstudiantil,Grado)
    VALUES(N'Sin especificar',@Doc,N'Prueba',N'CRUD',N'prueba@example.com',@Codigo,N'Sin asignar');
    DECLARE @Id INT=CONVERT(INT,SCOPE_IDENTITY());
    SELECT IdEstudiante,NumeroDocumento,Nombres,Apellidos FROM dbo.Estudiantes WHERE IdEstudiante=@Id;
    UPDATE dbo.Estudiantes SET Nombres=N'Actualizado' WHERE IdEstudiante=@Id;
    SELECT IdEstudiante,Nombres FROM dbo.Estudiantes WHERE IdEstudiante=@Id;
    DELETE dbo.Estudiantes WHERE IdEstudiante=@Id;
    SELECT COUNT(*) AS RegistrosRestantes FROM dbo.Estudiantes WHERE IdEstudiante=@Id;
    ROLLBACK;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT>0 ROLLBACK;
    THROW;
END CATCH;
GO
-- Integridad de la BD: no debe devolver filas de violaciones.
DBCC CHECKCONSTRAINTS WITH ALL_CONSTRAINTS;
GO
