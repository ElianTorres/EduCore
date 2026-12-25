namespace EduCore.App.Models
{
    // Representa una fila de la vista vw_AsignaturasDetalle.
    public class Asignatura
    {
        public int IdAsignatura { get; set; }
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public int IdDocente { get; set; }
        public string Docente { get; set; }
        public byte Creditos { get; set; }
        public bool Estado { get; set; }
        public string EstadoTexto { get { return Estado ? "Activa" : "Inactiva"; } }
    }
}
