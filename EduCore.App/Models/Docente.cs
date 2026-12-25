using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EduCore.App.Models
{
    /// <summary>
    /// Representa a un docente de la institución.
    /// </summary>
    public class Docente : Persona
    {
        public string Especialidad { get; set; }
        public string Telefono { get; set; }

        /// <summary>
        /// Crea un docente con sus datos personales, especialidad y teléfono.
        /// </summary>
        public Docente(string documento, string nombres, string apellidos, string correo, string especialidad, string telefono)
            : base(documento, nombres, apellidos, correo)
        {
            Especialidad = string.IsNullOrWhiteSpace(especialidad) ? "General" : especialidad.Trim();
            Telefono = string.IsNullOrWhiteSpace(telefono) ? "No registrado" : telefono.Trim();
        }

        /// <summary>
        /// Muestra los datos del docente junto con su especialidad.
        /// </summary>
        public override string ObtenerResumen()
        {
            return $"[Docente - {Especialidad}] {base.ObtenerResumen()}";
        }
    }
}

