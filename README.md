
EduCore - Sistema de Gestión Académica

Aplicación de escritorio desarrollada en C# (Windows Forms - .NET Framework 4.8) y SQL Server bajo una arquitectura en 3 capas (Forms, Models, Data) aplicando Programación Orientada a Objetos (herencia visual, encapsulamiento, polimorfismo y programación defensiva).

Integrantes

• Elian Torres – Arquitectura UI, Herencia Visual (FrmBase), Modelos POO, Gestión de Estudiantes/Docentes y Control de Roles.
• Andrés Buitrago – Diseño de Base de Datos (EduCoreDB), Capa de Acceso a Datos (ADO.NET), Autenticación y Módulos Académicos.

Módulos Principales

1. Autenticación y Panel Principal (FrmLogin / FrmMenuPrincipal): Inicio de sesión por usuario y contraseña con control de permisos por rol (Administrador, Docente y Estudiante).
2. Gestión de Estudiantes y Docentes: Registro, consulta, edición y eliminación con validación de integridad referencial.
3. Asignaturas, Pensum, Matrículas y Calificaciones: Control académico relacional conectado a SQL Server con generación de reportes.

Instrucciones de Ejecución

1. Abrir SQL Server Management Studio (SSMS) y restaurar el archivo Database/EduCoreDB_VF_BackUpI.bak (o ejecutar los scripts SQL del 01 al 06 en orden).
2. Abrir EduCore.slnx en Visual Studio.
3. Editar el archivo EduCore.App/App.config y cambiar Data Source=... por el nombre de su servidor SQL Server local.
4. Compilar y ejecutar con F5.

Credenciales de Prueba

• Administrador: Usuario Admin | Contraseña 1234567890
• Docente: Usuario Elian Torres | Contraseña 0987654321
• Estudiante: Usuario Andres Buitrago | Contraseña 1234567890
