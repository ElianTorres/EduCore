using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

namespace EduCore.App.Data
{
    internal static class RendimientoRepository
    {
        private const string Permiso = "(@rol=N'Administrador' OR (@rol=N'Docente' AND M.IdDocente=@doc) OR (@rol=N'Estudiante' AND M.IdEstudiante=@est))";
        private static SqlParameter[] Parametros(SesionUsuario s, params SqlParameter[] extra)
        {
            if(s==null) throw new ArgumentException("Inicia sesión.");
            var p=new List<SqlParameter> {SqlV3.P("@rol",SqlDbType.NVarChar,s.Rol,20),SqlV3.P("@doc",SqlDbType.Int,s.IdDocente),SqlV3.P("@est",SqlDbType.Int,s.IdEstudiante)};
            p.AddRange(extra);return p.ToArray();
        }
        private static SqlParameter Id(string n,int? id) {return SqlV3.P(n,SqlDbType.Int,id);}
        public static List<OpcionAcademica> Matriculas(SesionUsuario s)
        {
            var t=SqlV3.Tabla(@"SELECT M.IdMatricula,CONCAT(M.Estudiante,N' / ',M.Asignatura,N' / ',M.Periodo,N' ',M.Anio,N' (',M.EstadoMatricula,N')') AS Texto
FROM dbo.vw_MatriculasDetalle M WHERE "+Permiso+" ORDER BY M.Estudiante,M.Asignatura,M.Anio",Parametros(s));
            var lista=new List<OpcionAcademica>();
            foreach(DataRow r in t.Rows) lista.Add(new OpcionAcademica{Id=(int)r["IdMatricula"],Texto=(string)r["Texto"]});
            return lista;
        }
        public static DataTable Notas(SesionUsuario s,int m)
        {
            return SqlV3.Tabla(@"SELECT C.IdCalificacion,C.NombreEvaluacion,C.Porcentaje,C.Nota,C.FechaEvaluacion
FROM dbo.Calificaciones C JOIN dbo.vw_MatriculasDetalle M ON M.IdMatricula=C.IdMatricula
WHERE C.IdMatricula=@m AND "+Permiso+" ORDER BY C.FechaEvaluacion,C.IdCalificacion",Parametros(s,Id("@m",m)));
        }
        public static DataTable Reporte(SesionUsuario s,int? periodo,int? matricula)
        {
            return SqlV3.Tabla(@"SELECT R.IdMatricula,R.Estudiante,R.Asignatura,R.Docente,R.Periodo,R.Anio,R.EstadoMatricula,
R.PorcentajeEvaluado,R.NotaAcumulada,R.NotaDefinitiva
FROM dbo.vw_RendimientoAcademico R JOIN dbo.vw_MatriculasDetalle M ON M.IdMatricula=R.IdMatricula
WHERE "+Permiso+" AND (@p IS NULL OR R.IdPeriodo=@p) AND (@m IS NULL OR R.IdMatricula=@m) ORDER BY R.Estudiante,R.Anio,R.Periodo,R.Asignatura",Parametros(s,Id("@p",periodo),Id("@m",matricula)));
        }
        private const string Editable = @"EXISTS(SELECT 1 FROM dbo.vw_MatriculasDetalle M JOIN dbo.Periodos P ON P.IdPeriodo=M.IdPeriodo
WHERE M.IdMatricula=@m AND M.EstadoMatricula=N'Activa' AND P.Estado=N'En curso' AND "+Permiso+")";
        public static void Guardar(SesionUsuario s,int m,int? id,string nombre,decimal porcentaje,decimal nota,DateTime fecha)
        {
            if(s.Rol!="Administrador" && s.Rol!="Docente") throw new ArgumentException("Solo se permite consultar.");
            if(string.IsNullOrWhiteSpace(nombre)||nombre.Length>80||porcentaje<=0||porcentaje>100||nota<0||nota>5) throw new ArgumentException("Revisa nombre, nota (0 a 5) y porcentaje (mayor que 0 y hasta 100).");
            string sql=id.HasValue?
                "UPDATE dbo.Calificaciones SET NombreEvaluacion=@n,Porcentaje=@por,Nota=@nota,FechaEvaluacion=@f WHERE IdCalificacion=@id AND IdMatricula=@m AND "+Editable:
                "INSERT dbo.Calificaciones(IdMatricula,NombreEvaluacion,Porcentaje,Nota,FechaEvaluacion) SELECT @m,@n,@por,@nota,@f WHERE "+Editable;
            SqlV3.Cambio(sql,Parametros(s,Id("@m",m),Id("@id",id),SqlV3.P("@n",SqlDbType.NVarChar,nombre.Trim(),80),SqlV3.P("@por",SqlDbType.Decimal,porcentaje),SqlV3.P("@nota",SqlDbType.Decimal,nota),SqlV3.P("@f",SqlDbType.Date,fecha.Date)));
        }
        public static void Eliminar(SesionUsuario s,int m,int id)
        {
            if(s.Rol!="Administrador" && s.Rol!="Docente") throw new ArgumentException("Solo se permite consultar.");
            SqlV3.Cambio("DELETE dbo.Calificaciones WHERE IdCalificacion=@id AND IdMatricula=@m AND "+Editable,Parametros(s,Id("@id",id),Id("@m",m)));
        }
        public static DataTable Periodos(SesionUsuario s)
        {SqlV3.Admin(s); return SqlV3.Tabla("SELECT IdPeriodo,Nombre,Anio,FechaInicio,FechaFin,Estado FROM dbo.Periodos ORDER BY Anio,FechaInicio");}
        public static void GuardarPeriodo(SesionUsuario s,int? id,string nombre,int anio,DateTime inicio,DateTime fin,string estado)
        {
            SqlV3.Admin(s);
            if(string.IsNullOrWhiteSpace(nombre)||fin.Date<=inicio.Date) throw new ArgumentException("Nombre obligatorio y fecha final posterior a la inicial.");
            if(estado!="Planificado" && estado!="En curso" && estado!="Cerrado") throw new ArgumentException("Estado incorrecto.");
            SqlV3.Cambio(id.HasValue?
                "UPDATE dbo.Periodos SET Nombre=@n,Anio=@a,FechaInicio=@i,FechaFin=@f,Estado=@e WHERE IdPeriodo=@id":
                "INSERT dbo.Periodos(Nombre,Anio,FechaInicio,FechaFin,Estado) VALUES(@n,@a,@i,@f,@e)",
                Id("@id",id),SqlV3.P("@n",SqlDbType.NVarChar,nombre.Trim(),50),SqlV3.P("@a",SqlDbType.SmallInt,anio),
                SqlV3.P("@i",SqlDbType.Date,inicio.Date),SqlV3.P("@f",SqlDbType.Date,fin.Date),SqlV3.P("@e",SqlDbType.NVarChar,estado,20));
        }
    }
}
