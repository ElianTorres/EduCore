using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using EduCore.App.Data;
using EduCore.App.Models;

namespace EduCore.App.Forms
{
    public class FrmMatriculas : FrmBase
    {
        private readonly ComboBox cmbEstudiante = AcademicoUI.Combo();
        private readonly ComboBox cmbAsignatura = AcademicoUI.Combo();
        private readonly ComboBox cmbPeriodo = AcademicoUI.Combo();
        private readonly ComboBox cmbEstado = AcademicoUI.Combo();
        private readonly DateTimePicker dtpFecha = new DateTimePicker { Format = DateTimePickerFormat.Short };
        private readonly ComboBox filtroEstudiante = AcademicoUI.Combo(185);
        private readonly ComboBox filtroPeriodo = AcademicoUI.Combo(160);
        private readonly ComboBox filtroEstado = AcademicoUI.Combo(120);
        private readonly DataGridView dgvMatriculas = AcademicoUI.Tabla();
        private readonly Label lblTotal = new Label { AutoSize = true, Padding = new Padding(0,6,0,0) };
        private int idSeleccionado;
        private List<Matricula> matriculas = new List<Matricula>();

        public FrmMatriculas()
        {
            Text = "EduCore - Matrículas";
            lblTitulo.Text = "EduCore - Gestión de Matrículas";
            TableLayoutPanel editor, resultados;
            AcademicoUI.CrearCuerpo(this, out editor, out resultados);
            string[] estados = { "Pendiente", "Activa", "Cancelada", "Finalizada" };
            cmbEstado.Items.AddRange(estados);
            filtroEstado.Items.Add("Todos los estados");
            filtroEstado.Items.AddRange(estados);
            filtroEstado.SelectedIndex = 0;

            AcademicoUI.Campo(editor, "Estudiante", cmbEstudiante);
            AcademicoUI.Campo(editor, "Asignatura", cmbAsignatura);
            AcademicoUI.Campo(editor, "Periodo académico", cmbPeriodo);
            AcademicoUI.Campo(editor, "Fecha de matrícula", dtpFecha);
            AcademicoUI.Campo(editor, "Estado de matrícula", cmbEstado);
            AcademicoUI.Fila(editor, new Label { Text = "Periodo planificado: matrícula pendiente.\nPara activar, el periodo debe estar en curso.", AutoSize = true, MaximumSize = new Size(295, 0), ForeColor = SystemColors.ControlText });

            var botones = AcademicoUI.Barra();
            botones.Controls.Add(AcademicoUI.Boton("Registrar", (s,e) => AcademicoUI.Intentar(this, () => Guardar(true))));
            botones.Controls.Add(AcademicoUI.Boton("Editar", (s,e) => AcademicoUI.Intentar(this, () => Guardar(false))));
            botones.Controls.Add(AcademicoUI.Boton("Eliminar", (s,e) => AcademicoUI.Intentar(this, Eliminar)));
            botones.Controls.Add(AcademicoUI.Boton("Limpiar", (s,e) => Limpiar()));
            AcademicoUI.Fila(editor, botones);

            var filtro = AcademicoUI.Barra();
            filtro.Controls.Add(new Label { Text = "Estudiante", AutoSize = true, Margin = new Padding(0,7,4,0) });
            filtro.Controls.Add(filtroEstudiante);
            filtro.Controls.Add(new Label { Text = "Periodo", AutoSize = true, Margin = new Padding(4,7,4,0) });
            filtro.Controls.Add(filtroPeriodo);
            filtro.Controls.Add(filtroEstado);
            filtro.Controls.Add(AcademicoUI.Boton("Buscar", (s,e) => AcademicoUI.Intentar(this, Refrescar)));
            filtro.Controls.Add(AcademicoUI.Boton("Actualizar", (s,e) => AcademicoUI.Intentar(this, CargarTodo), 92));
            resultados.Controls.Add(filtro, 0, 0);

            AcademicoUI.Columna(dgvMatriculas, "CodigoEstudiantil", "Código", 85);
            AcademicoUI.Columna(dgvMatriculas, "Estudiante", "Estudiante", 150);
            AcademicoUI.Columna(dgvMatriculas, "Asignatura", "Asignatura", 175);
            AcademicoUI.Columna(dgvMatriculas, "Docente", "Docente", 140);
            AcademicoUI.Columna(dgvMatriculas, "PeriodoCompleto", "Periodo", 130);
            AcademicoUI.Columna(dgvMatriculas, "FechaMatricula", "Fecha", 95, "dd/MM/yyyy");
            AcademicoUI.Columna(dgvMatriculas, "EstadoMatricula", "Estado", 90);
            dgvMatriculas.CellClick += SeleccionarFila;
            resultados.Controls.Add(dgvMatriculas, 0, 1);
            resultados.Controls.Add(lblTotal, 0, 2);

            Limpiar();
            Shown += (s,e) => AcademicoUI.Intentar(this,CargarTodo);
        }

        private void CargarTodo()
        {
            var estudiantes = AcademicoRepository.Estudiantes();
            var periodos = AcademicoRepository.Periodos();
            AcademicoUI.Llenar(cmbEstudiante, estudiantes, false);
            AcademicoUI.Llenar(cmbAsignatura, AcademicoRepository.Asignaturas(), false);
            AcademicoUI.Llenar(cmbPeriodo, periodos, false);
            AcademicoUI.Llenar(filtroEstudiante, estudiantes, true);
            AcademicoUI.Llenar(filtroPeriodo, periodos, true);
            filtroEstado.SelectedIndex = 0;
            Refrescar();
        }

        private void Refrescar()
        {
            string estado = filtroEstado.SelectedIndex > 0 ? Convert.ToString(filtroEstado.SelectedItem) : null;
            matriculas = AcademicoRepository.BuscarMatriculas(AcademicoUI.Id(filtroEstudiante), null, AcademicoUI.Id(filtroPeriodo), estado);
            dgvMatriculas.DataSource = null;
            dgvMatriculas.DataSource = matriculas;
            lblTotal.Text = "Matrículas encontradas: " + matriculas.Count;
            Limpiar();
        }
        private void Limpiar()
        {
            idSeleccionado = 0;
            cmbEstudiante.SelectedIndex = -1; cmbAsignatura.SelectedIndex = -1; cmbPeriodo.SelectedIndex = -1;
            cmbEstado.SelectedIndex = 0; dtpFecha.Value = DateTime.Today;
            dgvMatriculas.ClearSelection();
            cmbEstudiante.Focus();
        }
        private void SeleccionarFila(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var m = dgvMatriculas.Rows[e.RowIndex].DataBoundItem as Matricula;
            if (m == null) return;
            idSeleccionado = m.IdMatricula;
            cmbEstudiante.SelectedValue = m.IdEstudiante;
            cmbAsignatura.SelectedValue = m.IdAsignatura;
            cmbPeriodo.SelectedValue = m.IdPeriodo;
            cmbEstado.SelectedItem = m.EstadoMatricula;
            dtpFecha.Value = m.FechaMatricula;
        }

        private void Guardar(bool nuevo)
        {
            if (!nuevo && idSeleccionado == 0) throw new ArgumentException("Selecciona una matrícula de la tabla.");
            if (nuevo && idSeleccionado != 0) throw new ArgumentException("Pulsa Limpiar antes de registrar una nueva matrícula.");
            var estudiante = AcademicoUI.Elegir(cmbEstudiante, "un estudiante");
            var asignatura = AcademicoUI.Elegir(cmbAsignatura, "una asignatura");
            var periodo = AcademicoUI.Elegir(cmbPeriodo, "un periodo");
            string estado = Convert.ToString(cmbEstado.SelectedItem);
            if (nuevo && estado != "Pendiente" && estado != "Activa")
                throw new ArgumentException("Una matrícula nueva debe ser pendiente o activa.");
            // SQL Server también valida las altas/reactivaciones, incluso desde otras pantallas.
            var anterior = matriculas.Find(m => m.IdMatricula == idSeleccionado);
            bool cambia = nuevo || anterior == null || anterior.IdEstudiante != estudiante.Id ||
                anterior.IdAsignatura != asignatura.Id || anterior.IdPeriodo != periodo.Id ||
                anterior.EstadoMatricula != estado;
            if (cambia && (estado == "Pendiente" || estado == "Activa"))
            {
                if (!estudiante.Habilitada || !asignatura.Habilitada || !periodo.Habilitada)
                    throw new ArgumentException("Estudiante y asignatura deben estar habilitados y el periodo no puede estar cerrado.");
                if (estado == "Activa" && periodo.Estado != "En curso")
                    throw new ArgumentException("Para activar una matrícula el periodo debe estar En curso; usa Pendiente.");
            }
            var mNueva = new Matricula {
                IdMatricula = nuevo ? 0 : idSeleccionado,
                IdEstudiante = estudiante.Id, IdAsignatura = asignatura.Id, IdPeriodo = periodo.Id,
                EstadoMatricula = estado, FechaMatricula = dtpFecha.Value.Date
            };
            AcademicoRepository.GuardarMatricula(mNueva);
            MessageBox.Show(this, nuevo ? "Matrícula registrada en SQL Server." : "Matrícula actualizada.", "EduCore");
            CargarTodo();
        }

        private void Eliminar()
        {
            if (idSeleccionado == 0) throw new ArgumentException("Selecciona una matrícula de la tabla.");
            if (!AcademicoUI.Confirmar(this, "¿Eliminar la matrícula seleccionada? Una matrícula con calificaciones no se puede eliminar.")) return;
            AcademicoRepository.EliminarMatricula(idSeleccionado);
            MessageBox.Show(this, "Matrícula eliminada.", "EduCore");
            CargarTodo();
        }
    }
}
