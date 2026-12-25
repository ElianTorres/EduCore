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

namespace EduCore.App.Forms
{
    /// <summary>
    /// Pantalla para registrar, consultar, editar y eliminar docentes.
    /// </summary>
    public partial class FrmDocentes : FrmBase
    {
        private List<Docente> _listaDocentes = new List<Docente>();

        public FrmDocentes()
        {
            InitializeComponent();
            lblTitulo.Text = "EduCore - Gestión de Docentes";
            IniciarDatos();
        }

        /// <summary>
        /// Carga las especialidades y los docentes de SQL Server.
        /// </summary>
        private void IniciarDatos()
        {
            cmbEspecialidad.Items.AddRange(new string[] { "Matemáticas", "Programación", "Bases de Datos", "Inglés", "Ciencias", "General" });
            cmbEspecialidad.SelectedIndex = 0;
            RefrescarTabla();
        }

        /// <summary>
        /// Actualiza los datos mostrados en el DataGridView y oculta columnas internas.
        /// </summary>
        private void RefrescarTabla()
        {
            _listaDocentes = PersonasRepository.Docentes();
            foreach (var persona in _listaDocentes)
                if (!cmbEspecialidad.Items.Contains(persona.Especialidad))
                    cmbEspecialidad.Items.Add(persona.Especialidad);
            dgvDocentes.DataSource = null;
            dgvDocentes.DataSource = _listaDocentes;
            dgvDocentes.ReadOnly = true;
            dgvDocentes.AllowUserToAddRows = false;
            dgvDocentes.AllowUserToDeleteRows = false;

            if (dgvDocentes.Columns["Id"] != null) dgvDocentes.Columns["Id"].Visible = false;
            if (dgvDocentes.Columns["NombreCompleto"] != null) dgvDocentes.Columns["NombreCompleto"].Visible = false;
            if (dgvDocentes.Columns["Activo"] != null) dgvDocentes.Columns["Activo"].Visible = false;
        }

        /// <summary>
        /// Limpia todas las cajas de texto y reinicia el formulario.
        /// </summary>
        private void LimpiarCampos()
        {
            txtDocumento.Clear();
            txtNombres.Clear();
            txtApellidos.Clear();
            txtCorreo.Clear();
            txtTelefono.Clear();
            cmbEspecialidad.SelectedIndex = 0;

            txtDocumento.Enabled = true;
            txtDocumento.Focus();
        }

        /// <summary>
        /// Busca un docente por su número de documento.
        /// </summary>
        private Docente BuscarPorDocumento(string documento)
        {
            foreach (Docente doc in _listaDocentes)
            {
                if (doc.Documento.Equals(documento.Trim(), StringComparison.OrdinalIgnoreCase))
                    return doc;
            }
            return null;
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                if (BuscarPorDocumento(txtDocumento.Text) != null)
                {
                    MessageBox.Show("Ya existe un docente con ese documento.", "Duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Docente nuevo = new Docente(
                    txtDocumento.Text,
                    txtNombres.Text,
                    txtApellidos.Text,
                    txtCorreo.Text,
                    cmbEspecialidad.SelectedItem?.ToString() ?? "General",
                    txtTelefono.Text
                );

                PersonasRepository.GuardarDocente(nuevo, true);
                RefrescarTabla();
                LimpiarCampos();
                MessageBox.Show("Docente registrado con éxito.", "EduCore", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                Docente doc = BuscarPorDocumento(txtDocumento.Text);
                if (doc == null)
                {
                    MessageBox.Show("Seleccione un docente de la tabla para editar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var editado = new Docente(txtDocumento.Text, txtNombres.Text, txtApellidos.Text,
                    txtCorreo.Text, cmbEspecialidad.SelectedItem?.ToString() ?? doc.Especialidad, txtTelefono.Text);
                editado.Id = doc.Id;
                editado.Activo = doc.Activo;
                PersonasRepository.GuardarDocente(editado, false);

                RefrescarTabla();
                LimpiarCampos();
                MessageBox.Show("Datos del docente actualizados.", "EduCore", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(PersonasRepository.MensajeError(ex), "EduCore", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            Docente doc = BuscarPorDocumento(txtDocumento.Text);
            if (doc == null)
            {
                MessageBox.Show("Seleccione un docente de la tabla para eliminar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult respuesta = MessageBox.Show(
                $"¿Seguro que deseas eliminar al docente {doc.NombreCompleto}?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                try
                {
                    PersonasRepository.EliminarDocente(doc.Id);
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

        private void dgvDocentes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvDocentes.Rows[e.RowIndex].DataBoundItem is Docente seleccionado)
            {
                txtDocumento.Text = seleccionado.Documento;
                txtNombres.Text = seleccionado.Nombres;
                txtApellidos.Text = seleccionado.Apellidos;
                txtCorreo.Text = seleccionado.Correo;
                cmbEspecialidad.SelectedItem = seleccionado.Especialidad;
                txtTelefono.Text = seleccionado.Telefono;

                txtDocumento.Enabled = false;
            }
        }
    }
}
