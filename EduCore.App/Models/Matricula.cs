using System;

namespace EduCore.App.Models
{
    // La matrícula relaciona tres claves; los nombres se leen con JOIN.
    public class Matricula
    {
        public int IdMatricula { get; set; }
        public int IdEstudiante { get; set; }
        public int IdAsignatura { get; set; }
        public int IdPeriodo { get; set; }
        public string CodigoEstudiantil { get; set; }
        public string Estudiante { get; set; }
        public string Asignatura { get; set; }
        public string Docente { get; set; }
        public string Periodo { get; set; }
        public int Anio { get; set; }
        public DateTime FechaMatricula { get; set; }
        public string EstadoMatricula { get; set; }
        public string PeriodoCompleto { get { return Periodo + " - " + Anio; } }
    }
}
