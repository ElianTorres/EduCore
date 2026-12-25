using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EduCore.App.Models
{
    /// <summary>
    /// Clase base con los datos comunes de estudiantes y docentes.
    /// </summary>
    public abstract class Persona
    {
        public int Id { get; set; }
        public string Documento { get; private set; }
        public string Nombres { get; private set; }
        public string Apellidos { get; private set; }
        public string Correo { get; private set; }
        public bool Activo { get; set; }
        public string EstadoTexto => Activo ? "Activo" : "Inactivo";

        /// <summary>
        /// Combina el nombre y el apellido de la persona.
        /// </summary>
        public string NombreCompleto => $"{Nombres} {Apellidos}";

        /// <summary>
        /// Crea una persona y verifica que sus datos estén completos.
        /// </summary>
        /// <param name="documento">Número de identificación único.</param>
        /// <param name="nombres">Nombres de la persona.</param>
        /// <param name="apellidos">Apellidos de la persona.</param>
        /// <param name="correo">Correo electrónico institucional o personal.</param>
        protected Persona(string documento, string nombres, string apellidos, string correo)
        {
            ActualizarDatos(documento, nombres, apellidos, correo);
            Activo = true;
        }

        /// <summary>
        /// Revisa los datos de la persona y los cambia si es necesario.
        /// </summary>
        public void ActualizarDatos(string documento, string nombres, string apellidos, string correo)
        {
            if (string.IsNullOrWhiteSpace(documento))
                throw new ArgumentException("El documento de identidad es obligatorio.");

            if (string.IsNullOrWhiteSpace(nombres) || string.IsNullOrWhiteSpace(apellidos))
                throw new ArgumentException("Los nombres y apellidos son obligatorios.");

            if (string.IsNullOrWhiteSpace(correo) || !correo.Contains("@"))
                throw new ArgumentException("Debe ingresar un correo electrónico válido.");

            Documento = documento.Trim();
            Nombres = nombres.Trim();
            Apellidos = apellidos.Trim();
            Correo = correo.Trim().ToLower();
        }

        /// <summary>
        /// Devuelve los datos principales de la persona en una línea.
        /// </summary>
        /// <returns>Cadena con los datos principales del perfil.</returns>
        public virtual string ObtenerResumen()
        {
            return $"{Documento} - {NombreCompleto} ({Correo})";
        }
    }
}


