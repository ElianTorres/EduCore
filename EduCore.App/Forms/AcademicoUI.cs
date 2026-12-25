using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using EduCore.App.Data;

namespace EduCore.App.Forms
{
    // Controles comunes; reutiliza la cabecera y colores de FrmBase.
    internal static class AcademicoUI
    {
        public static void CrearCuerpo(Form ventana, out TableLayoutPanel editor, out TableLayoutPanel resultados)
        {
            ventana.BackColor = SystemColors.GradientInactiveCaption;
            ventana.FormBorderStyle = FormBorderStyle.Sizable;
            ventana.MaximizeBox = true;
            ventana.ClientSize = new Size(1120, 600);
            ventana.MinimumSize = new Size(900, 570);

            var cuerpo = new TableLayoutPanel {
                Location = new Point(0, 50),
                Size = new Size(ventana.ClientSize.Width, ventana.ClientSize.Height - 50),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                Padding = new Padding(18, 16, 18, 12),
                ColumnCount = 2, RowCount = 1
            };
            cuerpo.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 326));
            cuerpo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            cuerpo.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            ventana.Controls.Add(cuerpo);

            var scroll = new Panel { Dock = DockStyle.Fill, AutoScroll = true, Margin = new Padding(0, 0, 14, 0) };
            editor = new TableLayoutPanel {
                Dock = DockStyle.Top, ColumnCount = 1, RowCount = 0, AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink, GrowStyle = TableLayoutPanelGrowStyle.AddRows
            };
            editor.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            scroll.Controls.Add(editor);
            cuerpo.Controls.Add(scroll, 0, 0);

            resultados = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3 };
            resultados.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            resultados.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            resultados.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            resultados.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            cuerpo.Controls.Add(resultados, 1, 0);
        }

        public static void Fila(TableLayoutPanel editor, Control control)
        {
            int fila = editor.RowCount++;
            editor.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            control.Margin = new Padding(0, 0, 0, 5);
            control.Dock = DockStyle.Top;
            editor.Controls.Add(control, 0, fila);
        }

        public static void Campo(TableLayoutPanel editor, string etiqueta, Control campo)
        {
            Fila(editor, new Label { Text = etiqueta, AutoSize = true });
            Fila(editor, campo);
        }

        public static TextBox Texto(int max, bool multilinea = false)
        {
            return new TextBox { MaxLength = max, Multiline = multilinea,
                Height = multilinea ? 58 : 26, ScrollBars = multilinea ? ScrollBars.Vertical : ScrollBars.None };
        }

        public static ComboBox Combo(int ancho = 300)
        {
            return new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList,
                Width = ancho, DropDownWidth = Math.Max(ancho, 360) };
        }

        public static FlowLayoutPanel Barra()
        {
            return new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink, WrapContents = true, FlowDirection = FlowDirection.LeftToRight,
                Margin = new Padding(0), Padding = new Padding(0) };
        }

        public static Button Boton(string texto, EventHandler accion, int ancho = 88)
        {
            var b = new Button { Text = texto, Width = ancho, Height = 31,
                UseVisualStyleBackColor = true, Margin = new Padding(0, 0, 5, 5) };
            b.Click += accion;
            return b;
        }

        public static DataGridView Tabla()
        {
            return new DataGridView {
                Dock = DockStyle.Fill, AutoGenerateColumns = false,
                ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false, MultiSelect = false, RowHeadersVisible = false,
                BackgroundColor = SystemColors.ActiveCaption, BorderStyle = BorderStyle.FixedSingle,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None
            };
        }

        public static void Columna(DataGridView tabla, string propiedad, string titulo, int ancho, string formato = null)
        {
            var col = new DataGridViewTextBoxColumn {
                DataPropertyName = propiedad, Name = propiedad, HeaderText = titulo,
                Width = ancho, MinimumWidth = 55, SortMode = DataGridViewColumnSortMode.NotSortable
            };
            if (formato != null) col.DefaultCellStyle.Format = formato;
            tabla.Columns.Add(col);
        }

        public static void Llenar(ComboBox combo, List<OpcionAcademica> opciones, bool incluirTodos)
        {
            // Cada ComboBox necesita su propia colección para selección independiente.
            var copia = new List<OpcionAcademica>(opciones);
            if (incluirTodos)
                copia.Insert(0, new OpcionAcademica { Id = 0, Texto = "Todos", Habilitada = true });
            combo.DataSource = null;
            combo.DisplayMember = "Texto";
            combo.ValueMember = "Id";
            combo.DataSource = copia;
            combo.SelectedIndex = incluirTodos ? 0 : -1;
        }

        public static int? Id(ComboBox combo)
        {
            var opcion = combo.SelectedItem as OpcionAcademica;
            return opcion == null || opcion.Id == 0 ? (int?)null : opcion.Id;
        }

        public static OpcionAcademica Elegir(ComboBox combo, string nombre)
        {
            var opcion = combo.SelectedItem as OpcionAcademica;
            if (opcion == null || opcion.Id == 0)
                throw new ArgumentException("Selecciona " + nombre + ".");
            return opcion;
        }

        public static void Intentar(Form ventana, Action accion)
        {
            try { accion(); }
            catch (Exception ex) {
                MessageBox.Show(ventana, AcademicoRepository.Error(ex), "EduCore",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        public static bool Confirmar(Form ventana, string mensaje)
        {
            return MessageBox.Show(ventana, mensaje, "Confirmar eliminación",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes;
        }
    }
}
