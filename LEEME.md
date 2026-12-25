# EduCore v2 — Asignaturas y Matrículas (integrante 2)

Basado en el ZIP del repositorio entregado por la integrante 1 (commit 784669dd0f26d69bce2a02090f44b908f38457bb). Es una copia independiente; el repositorio original no se modificó ni se publicó.

## Si ya probaste la versión anterior (caso de Andrés)
1. Detén EduCore (Shift+F5) y conserva la carpeta anterior como respaldo.
2. Extrae este ZIP en una carpeta nueva. Abre EduCore.slnx (o EduCore.App/EduCore.App.csproj).
3. NO ejecutes de nuevo los scripts SQL: esta versión usa exactamente la misma EduCoreDB y los seis procedimientos ya instalados. Los datos viven en SQL Server, no dentro del ZIP.
4. Comprueba App.config. Compila (Ctrl+Shift+B), ejecuta (F5), selecciona Administrador (selector de demostración, no autenticación) y abre Gestión de Asignaturas y Gestión de Matrículas.
5. Sigue el apartado Pruebas v2.

La versión conserva sin cambios los formularios y repositorio de estudiantes/docentes que ya comprobaste, así como los cuatro scripts SQL anteriores. Se agregaron modelos Asignatura/Matricula, AcademicoRepository.cs, controles comunes, formularios y dos botones al menú. Los nuevos formularios utilizan FrmBase; sus controles están construidos en C# en vez de archivos Designer separados.

## Primera instalación / actualización (solo compañeros con una BD no instalada)
1. Cierra EduCore si estaba abierto. En SSMS, conecta a `localhost\SQLEXPRESS` con autenticación de Windows. Si ya existe EduCoreDB, haz una copia de seguridad: clic derecho > Tareas > Copia de seguridad. No borrar ni restaurar encima de la original.
2. Abre `Database/01_EduCoreDB.sql` en SSMS y ejecuta todo. Revisa la pestaña Mensajes: no debe haber errores. Si aparece un error, detén el proceso; SSMS puede continuar con lotes posteriores aunque uno falle. Debe indicar 7 tablas principales.
3. `Database/02_Datos_Prueba.sql` es opcional; para tus compañeros que instalan desde cero, carga los datos ficticios. Si ya hiciste los registros anteriores no necesitas ejecutarlo. No añade cuentas de acceso. No reemplaza registros existentes. Si los datos actuales chocan con códigos o reglas, la transacción revierte y hay que revisar el motivo.
4. Ejecuta `Database/04_Operaciones_Academicas.sql` para crear seis procedimientos de asignaturas y matrículas. No insertan datos por sí solos.
5. Ejecuta `Database/03_Consultas_y_pruebas.sql` y revisa consultas, índices y CRUD temporal (se revierte; los IDENTITY pueden saltar números). La consulta de rendimiento debe mostrar a Laura con 4,20 y 100% si conservas los ejemplos. DBCC CHECKCONSTRAINTS no debe devolver violaciones.
6. Actualiza Tablas y Vistas en el Explorador de objetos. Actualiza el DER guardado para ver CodigoEstudiantil y Grado.

## Abrir la app integrada
- Extrae toda la carpeta. Abre EduCore.slnx con la misma versión de Visual Studio utilizada por tu compañera. Si tu versión no reconoce .slnx, abre EduCore.App/EduCore.App.csproj directamente. Se conserva .NET Framework 4.8 y Windows Forms, tal como en el repositorio.
- En EduCore.App/App.config está la conexión por defecto: servidor localhost\SQLEXPRESS, base EduCoreDB, autenticación de Windows. Si la instancia es otra, cambia Data Source. TrustServerCertificate=True es exclusivamente para desarrollo local; no se recomienda para producción.
- Se usa System.Data.SqlClient (ADO.NET de .NET Framework); no hace falta instalar Microsoft.Data.SqlClient para este código.
- Ejecuta con F5. Abre Estudiantes o Docentes. Los registros ya no son ejemplos precargados en memoria; se leen desde la base mediante SqlDataReader y se mantienen como List<T> para cumplir la unidad de colecciones.
- Registra un estudiante ficticio con documento y código únicos, edítalo, cierra y abre el formulario, comprueba persistencia y elimínalo. Repite con un docente ficticio que no tenga asignaturas. La FK evita borrar personas que tienen registros dependientes. Verifica desde SSMS.
- No publiques todavía sobre master: revisa cambios con el equipo y usa una rama de integración.

## Correspondencia con el código original
| C# | SQL |
| --- | --- |
| Persona.Id | IdEstudiante / IdDocente |
| Persona.Documento | NumeroDocumento |
| Persona.Activo | Estado BIT |
| Estudiante.CodigoEstudiantil | CodigoEstudiantil (nuevo, único) |
| Estudiante.Grado | Grado (nuevo) |
| Docente.Especialidad / Telefono | Especialidad / Telefono |

Campos nuevos de los estudiantes existentes: se asigna provisionalmente EST-<IdEstudiante> y Sin asignar si no había valores. No se cambia el documento ni sus matrículas. El formulario original no recoge TipoDocumento: al insertar se usa Sin especificar, y al editar se conserva el anterior. FechaNacimiento y Telefono de estudiante quedan sin modificar; si se desea capturarlos, agregar controles más adelante. El correo es obligatorio en los modelos actuales, aunque la tabla inicial lo permite nulo: para integrar registros externos sin correo habrá que completarlo o adaptar esa validación. La lista de grados y especialidades incluye valores previamente guardados. Código editable en la pantalla de estudiantes.

## Qué falta
- **Validación real en Windows/SQL Server:** Andrés confirmó la compilación de v1, conexión ADO.NET, CRUD de estudiantes/docentes y consultas SQL. Los formularios nuevos de v2 se revisaron estáticamente, no se compilaron ni ejecutaron aquí. Es necesario probarlos en su PC.
- Los formularios existentes de estudiantes y docentes fueron adaptados; no se rediseñaron. Se respetó la clase base Persona y colecciones.
- Las pantallas de asignaturas y matrículas se agregaron en v2: usan SqlParameter y CommandType.StoredProcedure. Las consultas devuelven List<Asignatura> y List<Matricula>; para guardar los procedimientos devuelven el identificador. No se introdujeron nuevos procedimientos ni tablas. Pendiente probar estas pantallas en el PC.
- Inicio de sesión, hash seguro (incluyendo sal y parámetros), sesión real y permisos por docente son tarea del integrante 3. El selector de roles original solo simula el acceso; no constituye autenticación. No publicar como sistema seguro.
- Calificaciones: notas de 0 a 5, porcentaje acumulado máximo 100, nota definitiva solamente al completar 100. No se adopta una nota mínima de aprobación sin acuerdo. Se conserva el ejemplo antiguo con matrícula pendiente; definir cuándo se permite registrar notas y las transiciones de estados con el integrante 3. Los historiales mantienen el docente actual, no uno por periodo; es una simplificación del alcance.
- Matrículas nuevas o reactivadas requieren estudiante/asignatura/docente activos y periodo no cerrado; para estado Activa se exige periodo En curso. Los periodos de ejemplo son planificados, por lo que se usa Pendiente. Estas reglas deben ser confirmadas por el equipo. No se impone un borrado en cascada. Los procedimientos previenen cambiar la identidad de una matrícula con notas; usar esos procedimientos en el módulo.
- No existe un .bak generado por un servidor SQL Server en este paquete; el archivo reproducible es SQL y puede crear o complementar la base de datos original.

## Pruebas v2 (orden recomendado)
1. Asignaturas: deben aparecer MAT101, CIE101 y TEC101. Buscar Mat devuelve Matemáticas y Tecnología e Informática. Probar filtro por estado.
2. Registrar Código PRU101 / Asignatura de prueba / Docente Carlos Ramirez / Créditos 2 / Estado Activa. Si PRU101 existe ya, utiliza otro código ficticio único. Seleccionar fila y cambiar créditos a 3 con Editar. Cerrar y abrir el formulario para confirmar persistencia. Conservar la asignatura para la siguiente prueba.
3. Matrículas: deben aparecer las cinco anteriores. Registrar a Daniel Lopez en PRU101, Periodo 1 - 2027 (Planificado), 10/01/2027, estado Pendiente. Intentar registrar los mismos datos otra vez: el sistema debe impedir duplicados. Intentar estado Activa mientras el periodo esté Planificado: debe rechazarse. Editar la matrícula de prueba a Cancelada; cerrar y volver a abrir para confirmar persistencia.
4. Probar filtrado por Daniel y periodo 1. Abrir SSMS y ejecutar el script 05_Validar_Modulos_v2.sql para comprobar registros persistentes mientras aún existen.
5. Intentar eliminar PRU101 mientras tenga la matrícula: se debe bloquear por FK. Luego eliminar exclusivamente la matrícula de prueba (sin notas), y posteriormente PRU101. No eliminar las matrículas originales.
6. Guardar capturas de cada éxito, y de los rechazos por duplicado y relaciones. La finalización de una matrícula y los permisos reales se deberán coordinar con el integrante 3; no se asume una política institucional de cierre o aprobación.

## Evidencias ACA
23/12: alrededor de 39:04 (objetivos), 49:14 (DER), 1:02:01 (ADO.NET), 1:11:20 (CRUD), 1:24:30 (parámetros), 1:25:33 (JOIN), 1:29:49 (índices). En el video, mostrar un CRUD con persistencia, una consulta JOIN, la estructura del DER y el uso de SqlParameter.
