/* Consulta de verificación: solo lectura, no expone hashes ni contraseñas.
   Ejecutar después de las pruebas de inicio de sesión y calificaciones. */
USE EduCoreDB;
GO
SELECT IdUsuario,NombreUsuario,Rol,IdDocente,IdEstudiante,
       CASE WHEN Estado=1 THEN N'Activo' ELSE N'Inactivo' END AS Estado
FROM dbo.Usuarios ORDER BY Rol,NombreUsuario;
SELECT IdPeriodo,Nombre,Anio,Estado FROM dbo.Periodos ORDER BY Anio,FechaInicio;
SELECT M.Estudiante,M.Asignatura,M.Docente,M.Periodo,M.EstadoMatricula,
       C.NombreEvaluacion,C.Porcentaje,C.Nota,C.FechaEvaluacion
FROM dbo.Calificaciones C
JOIN dbo.vw_MatriculasDetalle M ON M.IdMatricula=C.IdMatricula
ORDER BY M.Estudiante,M.Asignatura,C.FechaEvaluacion;
SELECT Estudiante,Asignatura,Periodo,Anio,EstadoMatricula,PorcentajeEvaluado,NotaAcumulada,NotaDefinitiva
FROM dbo.vw_RendimientoAcademico ORDER BY Estudiante,Asignatura;
SELECT IdMatricula,SUM(Porcentaje) AS Total
FROM dbo.Calificaciones GROUP BY IdMatricula HAVING SUM(Porcentaje)>100;
GO
