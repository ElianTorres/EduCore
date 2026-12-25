using System;
using System.Configuration;
using System.Data.SqlClient;

namespace EduCore.App.Data
{
    // Una conexión por operación. El bloque using del repositorio la cierra.
    internal static class ConexionBD
    {
        public static SqlConnection Crear()
        {
            var configuracion = ConfigurationManager.ConnectionStrings["EduCoreDB"];
            if (configuracion == null)
                throw new InvalidOperationException("Falta configurar EduCoreDB en App.config.");
            return new SqlConnection(configuracion.ConnectionString);
        }
        public static string Probar()
        {
            using (var cn = Crear())
            using (var cmd = new SqlCommand("SELECT DB_NAME()", cn))
            {
                cn.Open();
                return Convert.ToString(cmd.ExecuteScalar());
            }
        }
    }
}
