using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EduCore.App.Models;

namespace EduCore.App.Data
{
    // Datos de selección para ComboBox: el valor guardado siempre es el ID.
    public class OpcionAcademica
    {
        public int Id { get; set; }
        public string Texto { get; set; }
        public bool Habilitada { get; set; }
        public string Estado { get; set; }
        public override string ToString() { return Texto; }
    }

    internal static class AcademicoRepository
    {
        private static SqlCommand Procedimiento(SqlConnection cn, string nombre)
        {
            return new SqlCommand(nombre, cn) { CommandType = CommandType.StoredProcedure };
        }

        private static void Parametro(SqlCommand cmd, string nombre, SqlDbType tipo, object valor, int longitud = 0)
        {
            SqlParameter p = longitud > 0
                ? cmd.Parameters.Add(nombre, tipo, longitud)
                : cmd.Parameters.Add(nombre, tipo);
            p.Value = valor ?? DBNull.Value;
        }

        private static string Texto(SqlDataReader r, string columna)
        {
            return r[columna] == DBNull.Value ? "" : Convert.ToString(r[columna]);
        }

        public static List<Asignatura> BuscarAsignaturas(string texto, int? docente, bool? estado)
        {
            var lista = new List<Asignatura>();
            using (var cn = ConexionBD.Crear())
            using (var cmd = Procedimiento(cn, "dbo.BuscarAsignaturas"))
            {
                Parametro(cmd, "@Texto", SqlDbType.NVarChar, texto ?? "", 100);
                Parametro(cmd, "@IdDocente", SqlDbType.Int, docente);
                Parametro(cmd, "@Estado", SqlDbType.Bit, estado);
                cn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        lista.Add(new Asignatura {
                            IdAsignatura = Convert.ToInt32(r["IdAsignatura"]),
                            Codigo = Texto(r, "Codigo"), Nombre = Texto(r, "Nombre"),
                            Descripcion = Texto(r, "Descripcion"),
                            IdDocente = Convert.ToInt32(r["IdDocente"]),
                            Docente = Texto(r, "Docente"),
                            Creditos = Convert.ToByte(r["Creditos"]),
                            Estado = Convert.ToBoolean(r["Estado"])
                        });
                    }
                }
            }
            return lista;
        }

        public static int GuardarAsignatura(Asignatura a)
        {
            using (var cn = ConexionBD.Crear())
            using (var cmd = Procedimiento(cn, "dbo.GuardarAsignatura"))
            {
                Parametro(cmd, "@Codigo", SqlDbType.NVarChar, a.Codigo, 15);
                Parametro(cmd, "@Nombre", SqlDbType.NVarChar, a.Nombre, 100);
                Parametro(cmd, "@Descripcion", SqlDbType.NVarChar,
                    string.IsNullOrWhiteSpace(a.Descripcion) ? null : a.Descripcion, 250);
                Parametro(cmd, "@IdDocente", SqlDbType.Int, a.IdDocente);
                Parametro(cmd, "@Creditos", SqlDbType.TinyInt, a.Creditos);
                Parametro(cmd, "@Estado", SqlDbType.Bit, a.Estado);
                Parametro(cmd, "@IdAsignatura", SqlDbType.Int, a.IdAsignatura == 0 ? (int?)null : a.IdAsignatura);
                cn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public static void EliminarAsignatura(int id)
        {
            Eliminar("dbo.EliminarAsignatura", "@IdAsignatura", id);
        }

        public static List<Matricula> BuscarMatriculas(int? estudiante, int? asignatura, int? periodo, string estado)
        {
            var lista = new List<Matricula>();
            using (var cn = ConexionBD.Crear())
            using (var cmd = Procedimiento(cn, "dbo.BuscarMatriculas"))
            {
                Parametro(cmd, "@IdEstudiante", SqlDbType.Int, estudiante);
                Parametro(cmd, "@IdAsignatura", SqlDbType.Int, asignatura);
                Parametro(cmd, "@IdPeriodo", SqlDbType.Int, periodo);
                Parametro(cmd, "@Estado", SqlDbType.NVarChar, estado, 20);
                cn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        lista.Add(new Matricula {
                            IdMatricula = Convert.ToInt32(r["IdMatricula"]),
                            IdEstudiante = Convert.ToInt32(r["IdEstudiante"]),
                            IdAsignatura = Convert.ToInt32(r["IdAsignatura"]),
                            IdPeriodo = Convert.ToInt32(r["IdPeriodo"]),
                            CodigoEstudiantil = Texto(r, "CodigoEstudiantil"),
                            Estudiante = Texto(r, "Estudiante"),
                            Asignatura = Texto(r, "Asignatura"), Docente = Texto(r, "Docente"),
                            Periodo = Texto(r, "Periodo"), Anio = Convert.ToInt32(r["Anio"]),
                            FechaMatricula = Convert.ToDateTime(r["FechaMatricula"]),
                            EstadoMatricula = Texto(r, "EstadoMatricula")
                        });
                    }
                }
            }
            return lista;
        }

        public static int GuardarMatricula(Matricula m)
        {
            using (var cn = ConexionBD.Crear())
            using (var cmd = Procedimiento(cn, "dbo.GuardarMatricula"))
            {
                Parametro(cmd, "@IdEstudiante", SqlDbType.Int, m.IdEstudiante);
                Parametro(cmd, "@IdAsignatura", SqlDbType.Int, m.IdAsignatura);
                Parametro(cmd, "@IdPeriodo", SqlDbType.Int, m.IdPeriodo);
                Parametro(cmd, "@EstadoMatricula", SqlDbType.NVarChar, m.EstadoMatricula, 20);
                Parametro(cmd, "@FechaMatricula", SqlDbType.Date, m.FechaMatricula.Date);
                Parametro(cmd, "@IdMatricula", SqlDbType.Int, m.IdMatricula == 0 ? (int?)null : m.IdMatricula);
                cn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public static void EliminarMatricula(int id)
        {
            Eliminar("dbo.EliminarMatricula", "@IdMatricula", id);
        }

        private static void Eliminar(string procedimiento, string parametro, int id)
        {
            using (var cn = ConexionBD.Crear())
            using (var cmd = Procedimiento(cn, procedimiento))
            {
                Parametro(cmd, parametro, SqlDbType.Int, id);
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // Consultas fijas para llenar controles con información real.
        public static List<OpcionAcademica> Docentes()
        {
            return Opciones("SELECT IdDocente AS Id, CONCAT(Nombres,N' ',Apellidos,CASE WHEN Estado=0 THEN N' (Inactivo)' ELSE N'' END) AS Texto, Estado AS Habilitada, CASE WHEN Estado=1 THEN N'Activo' ELSE N'Inactivo' END AS EstadoTexto FROM dbo.Docentes ORDER BY Apellidos,Nombres");
        }
        public static List<OpcionAcademica> Estudiantes()
        {
            return Opciones("SELECT IdEstudiante AS Id, CONCAT(CodigoEstudiantil,N' - ',Nombres,N' ',Apellidos,CASE WHEN Estado=0 THEN N' (Inactivo)' ELSE N'' END) AS Texto, Estado AS Habilitada, CASE WHEN Estado=1 THEN N'Activo' ELSE N'Inactivo' END AS EstadoTexto FROM dbo.Estudiantes ORDER BY Apellidos,Nombres");
        }
        public static List<OpcionAcademica> Asignaturas()
        {
            return Opciones("SELECT A.IdAsignatura AS Id, CONCAT(A.Codigo,N' - ',A.Nombre,CASE WHEN A.Estado=0 THEN N' (Inactiva)' WHEN D.Estado=0 THEN N' (Docente inactivo)' ELSE N'' END) AS Texto, CONVERT(bit,CASE WHEN A.Estado=1 AND D.Estado=1 THEN 1 ELSE 0 END) AS Habilitada, CASE WHEN A.Estado=1 AND D.Estado=1 THEN N'Activa' ELSE N'No habilitada' END AS EstadoTexto FROM dbo.Asignaturas A JOIN dbo.Docentes D ON D.IdDocente=A.IdDocente ORDER BY A.Nombre");
        }
        public static List<OpcionAcademica> Periodos()
        {
            return Opciones("SELECT IdPeriodo AS Id, CONCAT(Nombre,N' - ',Anio,N' (',Estado,N')') AS Texto, CONVERT(bit,CASE WHEN Estado=N'Cerrado' THEN 0 ELSE 1 END) AS Habilitada, Estado AS EstadoTexto FROM dbo.Periodos ORDER BY Anio DESC,FechaInicio");
        }
        private static List<OpcionAcademica> Opciones(string sql)
        {
            var lista = new List<OpcionAcademica>();
            using (var cn = ConexionBD.Crear())
            using (var cmd = new SqlCommand(sql, cn))
            {
                cn.Open();
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                        lista.Add(new OpcionAcademica {
                            Id = Convert.ToInt32(r["Id"]), Texto = Texto(r,"Texto"),
                            Habilitada = Convert.ToBoolean(r["Habilitada"]), Estado = Texto(r,"EstadoTexto")
                        });
            }
            return lista;
        }
        public static string Error(Exception ex)
        {
            var sql = ex as SqlException;
            if (sql != null)
            {
                if (sql.Number == 2601 || sql.Number == 2627)
                    return "Ya existe un registro con ese identificador o combinación de datos (código, matrícula, evaluación o cuenta).";
                if (sql.Number == 547)
                    return "No se puede realizar la operación: existen registros relacionados o una restricción no se cumple. Para conservar el historial, desactiva la asignatura o cancela la matrícula.";
                if (sql.Number >= 51000 && sql.Number <= 51099) return sql.Message;
                if (sql.Number == 1205) return "Otra operación está usando los mismos datos. Actualiza y vuelve a intentarlo.";
            }
            return PersonasRepository.MensajeError(ex);
        }
    }
}
