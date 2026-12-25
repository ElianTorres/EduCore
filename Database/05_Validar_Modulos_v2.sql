/* Solo lectura. Ejecutar después de registrar los datos de demostración
   desde los formularios de v2; si usaste otro código, sustituye PRU101. */
USE EduCoreDB;
GO
DECLARE @Codigo NVARCHAR(15)=N'PRU101';
SELECT Codigo,Nombre,Docente,Creditos,EstadoTexto
FROM dbo.vw_AsignaturasDetalle
WHERE Codigo=@Codigo;
SELECT M.IdMatricula,M.Estudiante,M.Asignatura,M.Docente,M.Periodo,M.Anio,M.FechaMatricula,M.EstadoMatricula
FROM dbo.vw_MatriculasDetalle M
INNER JOIN dbo.Asignaturas A ON A.IdAsignatura=M.IdAsignatura
WHERE A.Codigo=@Codigo;
GO
SELECT IdMatricula,Estudiante,Asignatura,Periodo,Anio,EstadoMatricula
FROM dbo.vw_MatriculasDetalle ORDER BY Estudiante,Asignatura;
GO
