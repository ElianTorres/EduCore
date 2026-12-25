using EduCore.App.Data;
using EduCore.App.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace EduCore.App.Forms
{
    /// <summary>
    /// Pantalla para registrar, consultar, editar y eliminar estudiantes.
    /// </summary>
    public partial class FrmEstudiantes : FrmBase
    {
        // Colección tipada cargada desde SQL Server (requisito guía ACA)
        private List<Estudiante> _listaEstudiantes = new List<Estudiante>();

        public FrmEstudiantes()
        {
            InitializeComponent();
            lblTitulo.Text = "EduCore - Gestión de Estudiantes";
            IniciarDatos();
        }

        /// <summary>
        /// Llena el ComboBox y carga estudiantes de SQL Server.
        /// </summary>
        private void IniciarDatos()
        {
            cmbGrado.Items.AddRange(new string[] { "9°", "10°", "11°", "Semestre 1", "Semestre 2", "Sin asignar" });
            cmbGrado.SelectedIndex = 0;
            RefrescarTabla();
        }

        /// <summary>
        /// Muestra los datos actualizados de los estudiantes en el DataGridView.
        /// </summary>
        private void RefrescarTabla()
        {
            _listaEstudiantes = PersonasRepository.Estudiantes();
            foreach (var persona in _listaEstudiantes)
                if (!cmbGrado.Items.Contains(persona.Grado))
                    cmbGrado.Items.Add(persona.Grado);
            dgvEstudiantes.DataSource = null;
            dgvEstudiantes.DataSource = _listaEstudiantes;
            dgvEstudiantes.ReadOnly = true;
            dgvEstudiantes.AllowUserToAddRows = false;
            dgvEstudiantes.AllowUserToDeleteRows = false;
            if (dgvEstudiantes.Columns["Id"] != null) dgvEstudiantes.Columns["Id"].Visible = false;
            if (dgvEstudiantes.Columns["NombreCompleto"] != null) dgvEstudiantes.Columns["NombreCompleto"].Visible = false;
            if (dgvEstudiantes.Columns["Activo"] != null) dgvEstudiantes.Columns["Activo"].Visible = false;
        }

        /// <summary>
        /// Borra la información de los campos y deja el formulario limpio.
        /// </summary>
        private void LimpiarCampos()
        {
            txtDocumento.Clear();
            txtCodigo.Clear();
            txtNombres.Clear();
            txtApellidos.Clear();
            txtCorreo.Clear();
            cmbGrado.SelectedIndex = 0;

            txtDocumento.Enabled = true; // Habilita el campo de documento para poder modificarlo.
            txtDocumento.Focus();
        }

        /// <summary>
        /// Busca un estudiante por su número de documento.
        /// </summary>
        private Estudiante BuscarPorDocumento(string documento)
        {
            foreach (Estudiante est in _listaEstudiantes)
            {
                if (est.Documento.Equals(documento.Trim(), StringComparison.OrdinalIgnoreCase))
                    return est;
            }
            return null;
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                if (BuscarPorDocumento(txtDocumento.Text) != null)
                {
                    MessageBox.Show("Ya existe un estudiante con ese documento.", "Duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Estudiante nuevo = new Estudiante(
                    txtDocumento.Text,
                    txtNombres.Text,
                    txtApellidos.Text,
                    txtCorreo.Text,
                    txtCodigo.Text,
                    cmbGrado.SelectedItem?.ToString() ?? "Sin asignar"
                );

                PersonasRepository.GuardarEstudiante(nuevo, true);
                RefrescarTabla();

                LimpiarCampos();
                MessageBox.Show("Estudiante registrado con éxito.", "EduCore", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(PersonasRepository.MensajeError(ex), "EduCore", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            try
            {
                Estudiante est = BuscarPorDocumento(txtDocumento.Text);
                if (est == null)
                {
                    MessageBox.Show("Seleccione un estudiante de la tabla para editar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Llama al método de Persona para comprobar que los datos sean correctos.
                var editado = new Estudiante(txtDocumento.Text, txtNombres.Text, txtApellidos.Text,
                    txtCorreo.Text, txtCodigo.Text, cmbGrado.SelectedItem?.ToString() ?? est.Grado);
                editado.Id = est.Id;
                editado.Activo = est.Activo;
                PersonasRepository.GuardarEstudiante(editado, false);

                RefrescarTabla();
                LimpiarCampos();
                MessageBox.Show("Datos actualizados correctamente.", "EduCore", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(PersonasRepository.MensajeError(ex), "EduCore", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            Estudiante est = BuscarPorDocumento(txtDocumento.Text);
            if (est == null)
            {
                MessageBox.Show("Seleccione un estudiante de la tabla para eliminar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult respuesta = MessageBox.Show(
                $"¿Seguro que deseas eliminar a {est.NombreCompleto}?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                try
                {
                    PersonasRepository.EliminarEstudiante(est.Id);
                    RefrescarTabla();
                    LimpiarCampos();
                    MessageBox.Show("Registro eliminado.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(PersonasRepository.MensajeError(ex), "EduCore", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void dgvEstudiantes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvEstudiantes.Rows[e.RowIndex].DataBoundItem is Estudiante seleccionado)
            {
                txtDocumento.Text = seleccionado.Documento;
                txtCodigo.Text = seleccionado.CodigoEstudiantil;
                txtNombres.Text = seleccionado.Nombres;
                txtApellidos.Text = seleccionado.Apellidos;
                txtCorreo.Text = seleccionado.Correo;
                cmbGrado.SelectedItem = seleccionado.Grado;

                // Deshabilita el documento para evitar que se modifique al editar.
                txtDocumento.Enabled = false;
            }
        }
    }
}
