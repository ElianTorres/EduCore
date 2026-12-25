using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EduCore.App.Models
{
    /// <summary>
    /// Representa a un estudiante matriculado en la institución.
    /// </summary>
    public class Estudiante : Persona
    {
        public string CodigoEstudiantil { get; private set; }
        public string Grado { get; set; }

        /// <summary>
        /// Crea un estudiante con sus datos personales, código y grado.
        /// </summary>
        /// <param name="documento">Documento de identidad.</param>
        /// <param name="nombres">Nombres del estudiante.</param>
        /// <param name="apellidos">Apellidos del estudiante.</param>
        /// <param name="correo">Correo electrónico.</param>
        /// <param name="codigoEstudiantil">Código único asignado por la institución.</param>
        /// <param name="grado">Grado o semestre que cursa.</param>
        public Estudiante(string documento, string nombres, string apellidos, string correo, string codigoEstudiantil, string grado)
            : base(documento, nombres, apellidos, correo)
        {
            if (string.IsNullOrWhiteSpace(codigoEstudiantil))
                throw new ArgumentException("El código estudiantil es obligatorio.");

            CodigoEstudiantil = codigoEstudiantil.Trim().ToUpper();
            Grado = string.IsNullOrWhiteSpace(grado) ? "Sin asignar" : grado.Trim();
        }

        /// <summary>
        /// Muestra los datos del estudiante, incluyendo su código y grado.
        /// </summary>
        public override string ObtenerResumen()
        {
            return $"[Estudiante: {CodigoEstudiantil}] {base.ObtenerResumen()} - Grado: {Grado}";
        }
    }
}


