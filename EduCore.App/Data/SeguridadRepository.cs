using System;
using System.Data;
using System.Data.SqlClient;
using System.Net.Mail;
using System.Security.Cryptography;

namespace EduCore.App.Data
{
    public sealed class SesionUsuario
    {
        public int Id { get; internal set; }
        public string Nombre { get; internal set; }
        public string Rol { get; internal set; }
        public int? IdDocente { get; internal set; }
        public int? IdEstudiante { get; internal set; }
        public bool Administrador { get { return Rol == "Administrador"; } }
    }

    internal static class SqlV3
    {
        public static SqlParameter P(string n, SqlDbType t, object v, int size = 0)
        {
            var p = new SqlParameter(n, t) { Value = v ?? DBNull.Value };
            if (size != 0) p.Size = size;
            if (t == SqlDbType.Decimal) { p.Precision = 5; p.Scale = 2; }
            return p;
        }
        public static DataTable Tabla(string sql, params SqlParameter[] pars)
        {
            using (var cn = ConexionBD.Crear())
            using (var cmd = new SqlCommand(sql, cn))
            using (var da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.AddRange(pars);
                var dt = new DataTable(); da.Fill(dt); return dt;
            }
        }
        public static object Escalar(string sql, params SqlParameter[] pars)
        {
            using (var cn = ConexionBD.Crear())
            using (var cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.AddRange(pars); cn.Open(); return cmd.ExecuteScalar();
            }
        }
        public static void Admin(SesionUsuario s)
        {
            if (s == null || !s.Administrador) throw new ArgumentException("Operación exclusiva del administrador.");
        }
        public static void Cambio(string sql, params SqlParameter[] pars)
        {
            if (Convert.ToInt32(Escalar(sql + "; SELECT @@ROWCOUNT;", pars)) != 1)
                throw new ArgumentException("No se pudo efectuar el cambio. Revisa los permisos y el estado del registro.");
        }
    }

    internal static class SeguridadRepository
    {
        private const int Iteraciones = 600000;
        private static string Hash(string clave)
        {
            if (string.IsNullOrEmpty(clave) || clave.Length < 10 || clave.Length > 128)
                throw new ArgumentException("La contraseña debe tener entre 10 y 128 caracteres.");
            var sal = new byte[16];
            using (var rng = RandomNumberGenerator.Create()) rng.GetBytes(sal);
            using (var k = new Rfc2898DeriveBytes(clave, sal, Iteraciones, HashAlgorithmName.SHA256))
                return "PBKDF2-SHA256$" + Iteraciones + "$" + Convert.ToBase64String(sal) + "$" + Convert.ToBase64String(k.GetBytes(32));
        }
        private static bool Verificar(string clave, string valor)
        {
            try
            {
                var p = valor.Split('$');
                int i;
                if (p.Length != 4 || p[0] != "PBKDF2-SHA256" || !int.TryParse(p[1], out i) || i < 100000 || i > 1000000) return false;
                var sal = Convert.FromBase64String(p[2]);
                var esperado = Convert.FromBase64String(p[3]);
                if (sal.Length != 16 || esperado.Length != 32) return false;
                using (var k = new Rfc2898DeriveBytes(clave, sal, i, HashAlgorithmName.SHA256))
                {
                    var real = k.GetBytes(32); int diff = 0;
                    for (int j = 0; j < 32; j++) diff |= real[j] ^ esperado[j];
                    return diff == 0;
                }
            }
            catch (FormatException) { return false; }
        }
        public static bool SinUsuarios() { return Convert.ToInt32(SqlV3.Escalar("SELECT COUNT(*) FROM dbo.Usuarios")) == 0; }
        public static SesionUsuario Entrar(string nombre, string clave)
        {
            if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrEmpty(clave)) return null;
            var t = SqlV3.Tabla(@"SELECT U.IdUsuario,U.NombreUsuario,U.Rol,U.IdDocente,U.IdEstudiante,U.ContrasenaHash
FROM dbo.Usuarios U LEFT JOIN dbo.Docentes D ON D.IdDocente=U.IdDocente
LEFT JOIN dbo.Estudiantes E ON E.IdEstudiante=U.IdEstudiante
WHERE U.NombreUsuario=@n AND U.Estado=1 AND
(U.Rol=N'Administrador' OR (U.Rol=N'Docente' AND D.Estado=1) OR (U.Rol=N'Estudiante' AND E.Estado=1))",
                SqlV3.P("@n",SqlDbType.NVarChar,nombre.Trim(),50));
            if (t.Rows.Count != 1) return null;
            var r = t.Rows[0];
            if (!Verificar(clave,(string)r["ContrasenaHash"])) return null;
            return new SesionUsuario { Id=(int)r["IdUsuario"], Nombre=(string)r["NombreUsuario"], Rol=(string)r["Rol"],
                IdDocente=r.Field<int?>("IdDocente"), IdEstudiante=r.Field<int?>("IdEstudiante") };
        }
        private static SqlParameter[] Datos(string nombre,string correo,string clave,string rol,int? persona)
        {
            nombre=nombre.Trim(); correo=correo.Trim();
            if (nombre.Length==0 || nombre.Length>50 || correo.Length>120) throw new ArgumentException("Usuario o correo no válido.");
            try { if (new MailAddress(correo).Address != correo) throw new FormatException(); }
            catch (FormatException) { throw new ArgumentException("Correo no válido."); }
            if (rol!="Administrador" && rol!="Docente" && rol!="Estudiante") throw new ArgumentException("Rol no válido.");
            if (rol!="Administrador" && !persona.HasValue) throw new ArgumentException("Selecciona la persona vinculada.");
            return new[] {SqlV3.P("@n",SqlDbType.NVarChar,nombre,50),SqlV3.P("@c",SqlDbType.NVarChar,correo,120),
                SqlV3.P("@h",SqlDbType.NVarChar,Hash(clave),255),SqlV3.P("@r",SqlDbType.NVarChar,rol,20),
                SqlV3.P("@e",SqlDbType.Int,rol=="Estudiante"?persona:null),SqlV3.P("@d",SqlDbType.Int,rol=="Docente"?persona:null)};
        }
        private const string Insertar = "INSERT dbo.Usuarios(NombreUsuario,Correo,ContrasenaHash,Rol,IdEstudiante,IdDocente) VALUES(@n,@c,@h,@r,@e,@d)";
        public static void PrimerAdmin(string n,string c,string p)
        {
            var pars=Datos(n,c,p,"Administrador",null);
            using (var cn=ConexionBD.Crear())
            {
                cn.Open();
                using (var tx=cn.BeginTransaction())
                {
                    using (var cmd=new SqlCommand("SELECT COUNT(*) FROM dbo.Usuarios WITH(TABLOCKX,HOLDLOCK)",cn,tx))
                        if (Convert.ToInt32(cmd.ExecuteScalar())!=0) throw new ArgumentException("Ya existe una cuenta. Inicia sesión.");
                    using (var cmd=new SqlCommand(Insertar,cn,tx)) {cmd.Parameters.AddRange(pars);cmd.ExecuteNonQuery();}
                    tx.Commit();
                }
            }
        }
        public static void Crear(SesionUsuario s,string n,string c,string p,string rol,int? persona)
        { SqlV3.Admin(s); SqlV3.Cambio(Insertar,Datos(n,c,p,rol,persona)); }
        public static DataTable Usuarios(SesionUsuario s)
        {
            SqlV3.Admin(s);
            return SqlV3.Tabla(@"SELECT U.IdUsuario,U.NombreUsuario,U.Correo,U.Rol,
COALESCE(D.Nombres+N' '+D.Apellidos,E.Nombres+N' '+E.Apellidos,N'') AS Persona,
CASE WHEN U.Estado=1 THEN N'Activo' ELSE N'Inactivo' END AS Estado
FROM dbo.Usuarios U LEFT JOIN dbo.Docentes D ON D.IdDocente=U.IdDocente
LEFT JOIN dbo.Estudiantes E ON E.IdEstudiante=U.IdEstudiante ORDER BY U.NombreUsuario");
        }
        public static void Estado(SesionUsuario s,int id,bool activo)
        {
            SqlV3.Admin(s);
            if(id==s.Id) throw new ArgumentException("No puedes desactivar tu propia cuenta.");
            SqlV3.Cambio("UPDATE dbo.Usuarios SET Estado=@a WHERE IdUsuario=@id",SqlV3.P("@a",SqlDbType.Bit,activo),SqlV3.P("@id",SqlDbType.Int,id));
        }
        public static void Restablecer(SesionUsuario s,int id,string clave)
        {
            SqlV3.Admin(s);
            SqlV3.Cambio("UPDATE dbo.Usuarios SET ContrasenaHash=@h WHERE IdUsuario=@id",SqlV3.P("@h",SqlDbType.NVarChar,Hash(clave),255),SqlV3.P("@id",SqlDbType.Int,id));
        }
    }
}
