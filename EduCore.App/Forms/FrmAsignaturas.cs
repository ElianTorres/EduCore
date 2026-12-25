using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using EduCore.App.Data;
using EduCore.App.Models;

namespace EduCore.App.Forms
{
    public class FrmAsignaturas : FrmBase
    {
        private readonly TextBox txtCodigo = AcademicoUI.Texto(15);
        private readonly TextBox txtNombre = AcademicoUI.Texto(100);
        private readonly TextBox txtDescripcion = AcademicoUI.Texto(250, true);
        private readonly ComboBox cmbDocente = AcademicoUI.Combo();
        private readonly NumericUpDown numCreditos = new NumericUpDown { Minimum = 1, Maximum = 10, Value = 3 };
        private readonly ComboBox cmbEstado = AcademicoUI.Combo();
        private readonly TextBox txtBuscar = AcademicoUI.Texto(100);
        private readonly ComboBox cmbFiltroEstado = AcademicoUI.Combo(120);
        private readonly DataGridView dgvAsignaturas = AcademicoUI.Tabla();
        private readonly Label lblTotal = new Label { AutoSize = true, Padding = new Padding(0, 6, 0, 0) };
        private int idSeleccionado;
        private List<Asignatura> asignaturas = new List<Asignatura>();

        public FrmAsignaturas()
        {
            Text = "EduCore - Asignaturas";
            lblTitulo.Text = "EduCore - Gestión de Asignaturas";
            TableLayoutPanel editor, resultados;
            AcademicoUI.CrearCuerpo(this, out editor, out resultados);
            cmbEstado.Items.AddRange(new object[] { "Activa", "Inactiva" });
            cmbFiltroEstado.Items.AddRange(new object[] { "Todas", "Activas", "Inactivas" });
            cmbFiltroEstado.SelectedIndex = 0;

            AcademicoUI.Campo(editor, "Código", txtCodigo);
            AcademicoUI.Campo(editor, "Nombre de la asignatura", txtNombre);
            AcademicoUI.Campo(editor, "Descripción (opcional)", txtDescripcion);
            AcademicoUI.Campo(editor, "Docente responsable", cmbDocente);
            AcademicoUI.Campo(editor, "Créditos (1 a 10)", numCreditos);
            AcademicoUI.Campo(editor, "Estado", cmbEstado);
            var botones = AcademicoUI.Barra();
            botones.Controls.Add(AcademicoUI.Boton("Registrar", (s,e) => AcademicoUI.Intentar(this, () => Guardar(true))));
            botones.Controls.Add(AcademicoUI.Boton("Editar", (s,e) => AcademicoUI.Intentar(this, () => Guardar(false))));
            botones.Controls.Add(AcademicoUI.Boton("Eliminar", (s,e) => AcademicoUI.Intentar(this, Eliminar)));
            botones.Controls.Add(AcademicoUI.Boton("Limpiar", (s,e) => Limpiar()));
            AcademicoUI.Fila(editor, botones);

            var filtro = AcademicoUI.Barra();
            filtro.Controls.Add(new Label { Text = "Código o nombre", AutoSize = true, Margin = new Padding(0,7,5,0) });
            txtBuscar.Width = 160;
            filtro.Controls.Add(txtBuscar);
            filtro.Controls.Add(cmbFiltroEstado);
            filtro.Controls.Add(AcademicoUI.Boton("Buscar", (s,e) => AcademicoUI.Intentar(this, Refrescar)));
            filtro.Controls.Add(AcademicoUI.Boton("Actualizar", (s,e) => AcademicoUI.Intentar(this, CargarTodo), 92));
            txtBuscar.KeyDown += (s,e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; AcademicoUI.Intentar(this, Refrescar); } };
            resultados.Controls.Add(filtro, 0, 0);

            AcademicoUI.Columna(dgvAsignaturas, "Codigo", "Código", 86);
            AcademicoUI.Columna(dgvAsignaturas, "Nombre", "Asignatura", 190);
            AcademicoUI.Columna(dgvAsignaturas, "Docente", "Docente", 155);
            AcademicoUI.Columna(dgvAsignaturas, "Creditos", "Créditos", 68);
            AcademicoUI.Columna(dgvAsignaturas, "EstadoTexto", "Estado", 85);
            dgvAsignaturas.CellClick += SeleccionarFila;
            resultados.Controls.Add(dgvAsignaturas, 0, 1);
            resultados.Controls.Add(lblTotal, 0, 2);

            Limpiar();
            Shown += (s,e) => AcademicoUI.Intentar(this, CargarTodo);
        }

        private void CargarTodo()
        {
            AcademicoUI.Llenar(cmbDocente, AcademicoRepository.Docentes(), false);
            Refrescar();
        }

        private void Refrescar()
        {
            bool? estado = cmbFiltroEstado.SelectedIndex == 1 ? (bool?)true :
                cmbFiltroEstado.SelectedIndex == 2 ? (bool?)false : null;
            asignaturas = AcademicoRepository.BuscarAsignaturas(txtBuscar.Text.Trim(), null, estado);
            dgvAsignaturas.DataSource = null;
            dgvAsignaturas.DataSource = asignaturas;
            lblTotal.Text = "Asignaturas encontradas: " + asignaturas.Count;
            Limpiar();
        }

        private void Limpiar()
        {
            idSeleccionado = 0;
            txtCodigo.Clear(); txtNombre.Clear(); txtDescripcion.Clear();
            cmbDocente.SelectedIndex = -1;
            numCreditos.Value = 3; cmbEstado.SelectedIndex = 0;
            dgvAsignaturas.ClearSelection();
            txtCodigo.Focus();
        }

        private void SeleccionarFila(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var a = dgvAsignaturas.Rows[e.RowIndex].DataBoundItem as Asignatura;
            if (a == null) return;
            idSeleccionado = a.IdAsignatura;
            txtCodigo.Text = a.Codigo; txtNombre.Text = a.Nombre; txtDescripcion.Text = a.Descripcion;
            cmbDocente.SelectedValue = a.IdDocente;
            numCreditos.Value = a.Creditos; cmbEstado.SelectedIndex = a.Estado ? 0 : 1;
        }

        private void Guardar(bool nuevo)
        {
            if (!nuevo && idSeleccionado == 0) throw new ArgumentException("Selecciona una asignatura de la tabla para editar.");
            if (nuevo && idSeleccionado != 0) throw new ArgumentException("Pulsa Limpiar antes de registrar una nueva asignatura.");
            if (string.IsNullOrWhiteSpace(txtCodigo.Text) || string.IsNullOrWhiteSpace(txtNombre.Text))
                throw new ArgumentException("El código y el nombre son obligatorios.");
            var docente = AcademicoUI.Elegir(cmbDocente, "un docente");
            if (cmbEstado.SelectedIndex == 0 && !docente.Habilitada)
                throw new ArgumentException("Una asignatura activa requiere un docente activo.");
            var a = new Asignatura {
                IdAsignatura = nuevo ? 0 : idSeleccionado,
                Codigo = txtCodigo.Text.Trim(), Nombre = txtNombre.Text.Trim(),
                Descripcion = txtDescripcion.Text.Trim(), IdDocente = docente.Id,
                Creditos = Convert.ToByte(numCreditos.Value), Estado = cmbEstado.SelectedIndex == 0
            };
            AcademicoRepository.GuardarAsignatura(a);
            MessageBox.Show(this, nuevo ? "Asignatura registrada en SQL Server." : "Asignatura actualizada.", "EduCore");
            txtBuscar.Clear(); cmbFiltroEstado.SelectedIndex = 0;
            CargarTodo();
        }

        private void Eliminar()
        {
            if (idSeleccionado == 0) throw new ArgumentException("Selecciona una asignatura de la tabla.");
            if (!AcademicoUI.Confirmar(this, "¿Eliminar " + txtNombre.Text + "? Las asignaturas con matrículas no se pueden eliminar.")) return;
            AcademicoRepository.EliminarAsignatura(idSeleccionado);
            MessageBox.Show(this, "Asignatura eliminada.", "EduCore");
            CargarTodo();
        }
    }
}
