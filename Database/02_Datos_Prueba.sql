/* Opcional. Datos ficticios. No reemplaza registros existentes.
   Usa códigos y documentos para resolver claves en vez de asumir IDs.
*/
USE EduCoreDB;
GO
SET XACT_ABORT ON;
BEGIN TRY
    BEGIN TRAN;
    INSERT dbo.Estudiantes(TipoDocumento,NumeroDocumento,Nombres,Apellidos,FechaNacimiento,Correo,Telefono,CodigoEstudiantil,Grado)
    SELECT V.Tipo,V.Documento,V.Nombres,V.Apellidos,V.Nacimiento,V.Correo,V.Telefono,V.Codigo,V.Grado
    FROM (VALUES
      (N'TI',N'100000001',N'Laura',N'Martinez',CONVERT(date,'20080515'),N'laura@example.com',N'3001234567',N'DEMO-001',N'10°'),
      (N'TI',N'100000002',N'Daniel',N'Lopez',CONVERT(date,'20070920'),N'daniel@example.com',N'3007654321',N'DEMO-002',N'11°')
    ) V(Tipo,Documento,Nombres,Apellidos,Nacimiento,Correo,Telefono,Codigo,Grado)
    WHERE NOT EXISTS(SELECT 1 FROM dbo.Estudiantes E WHERE E.NumeroDocumento=V.Documento);

    INSERT dbo.Docentes(TipoDocumento,NumeroDocumento,Nombres,Apellidos,Correo,Telefono,Especialidad)
    SELECT V.Tipo,V.Documento,V.Nombres,V.Apellidos,V.Correo,V.Telefono,V.Especialidad
    FROM (VALUES
      (N'CC',N'800000001',N'Carlos',N'Ramirez',N'carlos@example.com',N'3101234567',N'Matematicas'),
      (N'CC',N'800000002',N'Maria',N'Gonzalez',N'maria@example.com',N'3111234567',N'Ciencias Naturales'),
      (N'CC',N'800000003',N'Andres',N'Rodriguez',N'andres@example.com',N'3121234567',N'Tecnologia e Informatica')
    ) V(Tipo,Documento,Nombres,Apellidos,Correo,Telefono,Especialidad)
    WHERE NOT EXISTS(SELECT 1 FROM dbo.Docentes D WHERE D.NumeroDocumento=V.Documento);

    INSERT dbo.Asignaturas(Codigo,Nombre,Descripcion,IdDocente,Creditos)
    SELECT V.Codigo,V.Nombre,V.Descripcion,D.IdDocente,V.Creditos
    FROM (VALUES
      (N'MAT101',N'Matematicas',N'Fundamentos de matematicas',N'800000001',4),
      (N'CIE101',N'Ciencias Naturales',N'Estudio de las ciencias naturales',N'800000002',3),
      (N'TEC101',N'Tecnologia e Informatica',N'Fundamentos de tecnologia e informatica',N'800000003',3)
    ) V(Codigo,Nombre,Descripcion,Documento,Creditos)
    JOIN dbo.Docentes D ON D.NumeroDocumento=V.Documento
    WHERE NOT EXISTS(SELECT 1 FROM dbo.Asignaturas A WHERE A.Codigo=V.Codigo);

    INSERT dbo.Periodos(Nombre,Anio,FechaInicio,FechaFin)
    SELECT V.Nombre,2027,V.Inicio,V.Fin
    FROM (VALUES (N'Periodo 1',CONVERT(date,'20270118'),CONVERT(date,'20270615')),
                 (N'Periodo 2',CONVERT(date,'20270712'),CONVERT(date,'20271130'))) V(Nombre,Inicio,Fin)
    WHERE NOT EXISTS(SELECT 1 FROM dbo.Periodos P WHERE P.Nombre=V.Nombre AND P.Anio=2027);

    INSERT dbo.Matriculas(IdEstudiante,IdAsignatura,IdPeriodo,FechaMatricula,EstadoMatricula)
    SELECT E.IdEstudiante,A.IdAsignatura,P.IdPeriodo,V.Fecha,N'Pendiente'
    FROM (VALUES (N'100000001',N'MAT101',N'Periodo 1',CONVERT(date,'20270110')),
       (N'100000001',N'CIE101',N'Periodo 1',CONVERT(date,'20270110')),
       (N'100000001',N'TEC101',N'Periodo 1',CONVERT(date,'20270110')),
       (N'100000002',N'MAT101',N'Periodo 1',CONVERT(date,'20270111')),
       (N'100000002',N'TEC101',N'Periodo 2',CONVERT(date,'20270705'))) V(Documento,Codigo,Periodo,Fecha)
    JOIN dbo.Estudiantes E ON E.NumeroDocumento=V.Documento
    JOIN dbo.Asignaturas A ON A.Codigo=V.Codigo
    JOIN dbo.Periodos P ON P.Nombre=V.Periodo AND P.Anio=2027
    WHERE NOT EXISTS(SELECT 1 FROM dbo.Matriculas M WHERE M.IdEstudiante=E.IdEstudiante AND M.IdAsignatura=A.IdAsignatura AND M.IdPeriodo=P.IdPeriodo);

    -- Se conserva el ejemplo anterior de Laura (datos académicos ficticios).
    INSERT dbo.Calificaciones(IdMatricula,NombreEvaluacion,Porcentaje,Nota,FechaEvaluacion)
    SELECT M.IdMatricula,V.Evaluacion,V.Peso,V.Nota,V.Fecha
    FROM dbo.Matriculas M
    JOIN dbo.Estudiantes E ON E.IdEstudiante=M.IdEstudiante AND E.NumeroDocumento=N'100000001'
    JOIN dbo.Asignaturas A ON A.IdAsignatura=M.IdAsignatura AND A.Codigo=N'MAT101'
    JOIN dbo.Periodos P ON P.IdPeriodo=M.IdPeriodo AND P.Nombre=N'Periodo 1' AND P.Anio=2027
    CROSS JOIN (VALUES (N'Primer parcial',30.00,4.20,CONVERT(date,'20270315')),
                       (N'Segundo parcial',30.00,3.80,CONVERT(date,'20270420')),
                       (N'Trabajo final',40.00,4.50,CONVERT(date,'20270601'))) V(Evaluacion,Peso,Nota,Fecha)
    WHERE NOT EXISTS(SELECT 1 FROM dbo.Calificaciones C WHERE C.IdMatricula=M.IdMatricula AND C.NombreEvaluacion=V.Evaluacion);

    -- Usuarios se crean con hash y sal desde C# por el integrante 3.
    COMMIT;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT>0 ROLLBACK;
    THROW;
END CATCH;
GO
SELECT IdMatricula,Estudiante,Asignatura,Periodo,Anio,EstadoMatricula FROM dbo.vw_MatriculasDetalle;
SELECT Estudiante,Asignatura,PorcentajeEvaluado,NotaDefinitiva FROM dbo.vw_RendimientoAcademico;
GO
