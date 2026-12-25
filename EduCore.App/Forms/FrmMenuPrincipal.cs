using EduCore.App.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EduCore.App.Forms
{
    /// <summary>
    /// Menú principal de EduCore con navegación entre módulos y control de permisos por rol.
    /// </summary>
    public partial class FrmMenuPrincipal : FrmBase
    {
        public FrmMenuPrincipal()
        {
            InitializeComponent();
            lblTitulo.Text = "EduCore - Panel Principal";
            ConfigurarRoles();
        }

        /// <summary>
        /// Carga los roles disponibles en el selector y aplica permisos iniciales.
        /// </summary>
        private void ConfigurarRoles()
        {
            cmbRol.Items.AddRange(new string[] { "Administrador", "Docente" });
            cmbRol.SelectedIndex = 0;
        }

        /// <summary>
        /// Habilita o bloquea botones según el rol seleccionado.
        /// </summary>
        private void cmbRol_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool esAdmin = cmbRol.SelectedItem?.ToString() == "Administrador";

            btnEstudiantes.Enabled = esAdmin;
            btnDocentes.Enabled = esAdmin;
            btnAsignaturas.Enabled = esAdmin;
            btnMatriculas.Enabled = esAdmin;
            btnCalificaciones.Enabled = true;
        }

        private void btnEstudiantes_Click(object sender, EventArgs e)
        {
            try
            {
                using (var ventana = new FrmEstudiantes())
                    ventana.ShowDialog(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show(PersonasRepository.MensajeError(ex), "Conexión / datos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnDocentes_Click(object sender, EventArgs e)
        {
            try
            {
                using (var ventana = new FrmDocentes())
                    ventana.ShowDialog(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show(PersonasRepository.MensajeError(ex), "Conexión / datos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnAsignaturas_Click(object sender, EventArgs e)
        {
            AcademicoUI.Intentar(this, () => {
                using (var ventana = new FrmAsignaturas()) ventana.ShowDialog(this);
            });
        }

        private void btnMatriculas_Click(object sender, EventArgs e)
        {
            AcademicoUI.Intentar(this, () => {
                using (var ventana = new FrmMatriculas()) ventana.ShowDialog(this);
            });
        }

        private void btnCalificaciones_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Módulo de Calificaciones en construcción (Integración pendiente).", "EduCore", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}