using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EduCore.App.Models;

namespace EduCore.App.Data
{
    // SQL fijo y parámetros tipados. La lista se vuelve a cargar desde la BD.
    internal static class PersonasRepository
    {
        private static void Texto(SqlCommand cmd, string campo, int longitud, string valor)
        {
            if (valor != null && valor.Length > longitud)
                throw new ArgumentException(campo + " excede " + longitud + " caracteres.");
            cmd.Parameters.Add(campo, SqlDbType.NVarChar, longitud).Value =
                (object)valor ?? DBNull.Value;
        }
        private static void DatosPersona(SqlCommand cmd, Persona p)
        {
            Texto(cmd, "@Documento", 20, p.Documento);
            Texto(cmd, "@Nombres", 60, p.Nombres);
            Texto(cmd, "@Apellidos", 60, p.Apellidos);
            Texto(cmd, "@Correo", 120, p.Correo);
        }
        private static void Id(SqlCommand cmd, int id)
        {
            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
        }
        private static string TextoBD(SqlDataReader r, string campo)
        {
            return r[campo] == DBNull.Value ? null : Convert.ToString(r[campo]);
        }

        public static List<Estudiante> Estudiantes()
        {
            var lista = new List<Estudiante>();
            using (var cn = ConexionBD.Crear())
            using (var cmd = new SqlCommand(
                "SELECT IdEstudiante,NumeroDocumento,Nombres,Apellidos,Correo,CodigoEstudiantil,Grado,Estado " +
                "FROM dbo.Estudiantes ORDER BY Apellidos,Nombres", cn))
            {
                cn.Open();
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                    {
                        var e = new Estudiante(TextoBD(r,"NumeroDocumento"),TextoBD(r,"Nombres"),
                            TextoBD(r,"Apellidos"),TextoBD(r,"Correo"),TextoBD(r,"CodigoEstudiantil"),TextoBD(r,"Grado"));
                        e.Id = Convert.ToInt32(r["IdEstudiante"]);
                        e.Activo = Convert.ToBoolean(r["Estado"]);
                        lista.Add(e);
                    }
            }
            return lista;
        }
        public static List<Docente> Docentes()
        {
            var lista = new List<Docente>();
            using (var cn = ConexionBD.Crear())
            using (var cmd = new SqlCommand(
                "SELECT IdDocente,NumeroDocumento,Nombres,Apellidos,Correo,Especialidad,Telefono,Estado " +
                "FROM dbo.Docentes ORDER BY Apellidos,Nombres", cn))
            {
                cn.Open();
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                    {
                        var d = new Docente(TextoBD(r,"NumeroDocumento"),TextoBD(r,"Nombres"),
                            TextoBD(r,"Apellidos"),TextoBD(r,"Correo"),TextoBD(r,"Especialidad"),TextoBD(r,"Telefono"));
                        d.Id = Convert.ToInt32(r["IdDocente"]);
                        d.Activo = Convert.ToBoolean(r["Estado"]);
                        lista.Add(d);
                    }
            }
            return lista;
        }

        public static void GuardarEstudiante(Estudiante e, bool nuevo)
        {
            const string insert = "INSERT dbo.Estudiantes(TipoDocumento,NumeroDocumento,Nombres,Apellidos,Correo,CodigoEstudiantil,Grado) " +
                "VALUES(N'Sin especificar',@Documento,@Nombres,@Apellidos,@Correo,@Codigo,@Grado)";
            const string update = "UPDATE dbo.Estudiantes SET NumeroDocumento=@Documento,Nombres=@Nombres,Apellidos=@Apellidos," +
                "Correo=@Correo,CodigoEstudiantil=@Codigo,Grado=@Grado WHERE IdEstudiante=@Id";
            using (var cn = ConexionBD.Crear())
            using (var cmd = new SqlCommand(nuevo ? insert : update,cn))
            {
                DatosPersona(cmd,e);
                Texto(cmd,"@Codigo",30,e.CodigoEstudiantil);
                Texto(cmd,"@Grado",30,e.Grado);
                if (!nuevo) Id(cmd,e.Id);
                cn.Open();
                if (cmd.ExecuteNonQuery() != 1)
                    throw new InvalidOperationException("No se guardó el estudiante. Actualice la lista.");
            }
        }
        public static void GuardarDocente(Docente d, bool nuevo)
        {
            const string insert = "INSERT dbo.Docentes(TipoDocumento,NumeroDocumento,Nombres,Apellidos,Correo,Especialidad,Telefono) " +
                "VALUES(N'Sin especificar',@Documento,@Nombres,@Apellidos,@Correo,@Especialidad,@Telefono)";
            const string update = "UPDATE dbo.Docentes SET NumeroDocumento=@Documento,Nombres=@Nombres,Apellidos=@Apellidos," +
                "Correo=@Correo,Especialidad=@Especialidad,Telefono=@Telefono WHERE IdDocente=@Id";
            using (var cn = ConexionBD.Crear())
            using (var cmd = new SqlCommand(nuevo ? insert : update,cn))
            {
                DatosPersona(cmd,d);
                Texto(cmd,"@Especialidad",80,d.Especialidad);
                Texto(cmd,"@Telefono",20,d.Telefono=="No registrado" ? null : d.Telefono);
                if (!nuevo) Id(cmd,d.Id);
                cn.Open();
                if (cmd.ExecuteNonQuery() != 1)
                    throw new InvalidOperationException("No se guardó el docente. Actualice la lista.");
            }
        }
        public static void EliminarEstudiante(int id)
        {
            Eliminar("DELETE dbo.Estudiantes WHERE IdEstudiante=@Id",id);
        }
        public static void EliminarDocente(int id)
        {
            Eliminar("DELETE dbo.Docentes WHERE IdDocente=@Id",id);
        }
        private static void Eliminar(string sql,int id)
        {
            using (var cn = ConexionBD.Crear())
            using (var cmd = new SqlCommand(sql,cn))
            {
                Id(cmd,id);
                cn.Open();
                if (cmd.ExecuteNonQuery() != 1)
                    throw new InvalidOperationException("El registro ya no existe.");
            }
        }

        public static string MensajeError(Exception ex)
        {
            var sql = ex as SqlException;
            if (sql != null)
            {
                if (sql.Number == 2601 || sql.Number == 2627)
                    return "Ya existe un registro con el documento o código indicado.";
                if (sql.Number == 547)
                    return "La operación no es válida: hay registros relacionados o se incumple una restricción.";
                return "Error de SQL Server (" + sql.Number + "): " + sql.Message;
            }
            return ex.Message;
        }
    }
}
