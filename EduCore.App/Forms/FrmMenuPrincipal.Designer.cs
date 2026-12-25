namespace EduCore.App.Forms
{
    partial class FrmMenuPrincipal
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblRol = new System.Windows.Forms.Label();
            this.cmbRol = new System.Windows.Forms.ComboBox();
            this.btnEstudiantes = new System.Windows.Forms.Button();
            this.btnDocentes = new System.Windows.Forms.Button();
            this.btnAsignaturas = new System.Windows.Forms.Button();
            this.btnMatriculas = new System.Windows.Forms.Button();
            this.btnCalificaciones = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblRol
            // 
            this.lblRol.AutoSize = true;
            this.lblRol.Location = new System.Drawing.Point(273, 77);
            this.lblRol.Name = "lblRol";
            this.lblRol.Size = new System.Drawing.Size(68, 19);
            this.lblRol.TabIndex = 1;
            this.lblRol.Text = "Rol activo";
            // 
            // cmbRol
            // 
            this.cmbRol.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRol.FormattingEnabled = true;
            this.cmbRol.Location = new System.Drawing.Point(354, 74);
            this.cmbRol.Name = "cmbRol";
            this.cmbRol.Size = new System.Drawing.Size(180, 25);
            this.cmbRol.TabIndex = 2;
            this.cmbRol.SelectedIndexChanged += new System.EventHandler(this.cmbRol_SelectedIndexChanged);
            // 
            // btnEstudiantes
            // 
            this.btnEstudiantes.Location = new System.Drawing.Point(173, 137);
            this.btnEstudiantes.Name = "btnEstudiantes";
            this.btnEstudiantes.Size = new System.Drawing.Size(429, 45);
            this.btnEstudiantes.TabIndex = 3;
            this.btnEstudiantes.Text = "Gestión de Estudiantes";
            this.btnEstudiantes.UseVisualStyleBackColor = true;
            this.btnEstudiantes.Click += new System.EventHandler(this.btnEstudiantes_Click);
            // 
            // btnDocentes
            // 
            this.btnDocentes.Location = new System.Drawing.Point(173, 199);
            this.btnDocentes.Name = "btnDocentes";
            this.btnDocentes.Size = new System.Drawing.Size(429, 45);
            this.btnDocentes.TabIndex = 4;
            this.btnDocentes.Text = "Gestión de Docentes";
            this.btnDocentes.UseVisualStyleBackColor = true;
            this.btnDocentes.Click += new System.EventHandler(this.btnDocentes_Click);
            // 
            // btnAsignaturas
            this.btnAsignaturas.Location = new System.Drawing.Point(173, 261);
            this.btnAsignaturas.Name = "btnAsignaturas";
            this.btnAsignaturas.Size = new System.Drawing.Size(429, 45);
            this.btnAsignaturas.TabIndex = 5;
            this.btnAsignaturas.Text = "Gestión de Asignaturas";
            this.btnAsignaturas.UseVisualStyleBackColor = true;
            this.btnAsignaturas.Click += new System.EventHandler(this.btnAsignaturas_Click);
            //
            // btnMatriculas
            this.btnMatriculas.Location = new System.Drawing.Point(173, 323);
            this.btnMatriculas.Name = "btnMatriculas";
            this.btnMatriculas.Size = new System.Drawing.Size(429, 45);
            this.btnMatriculas.TabIndex = 6;
            this.btnMatriculas.Text = "Gestión de Matrículas";
            this.btnMatriculas.UseVisualStyleBackColor = true;
            this.btnMatriculas.Click += new System.EventHandler(this.btnMatriculas_Click);
            //
            // btnCalificaciones
            // 
            this.btnCalificaciones.Location = new System.Drawing.Point(173, 385);
            this.btnCalificaciones.Name = "btnCalificaciones";
            this.btnCalificaciones.Size = new System.Drawing.Size(429, 45);
            this.btnCalificaciones.TabIndex = 7;
            this.btnCalificaciones.Text = "Calificaciones";
            this.btnCalificaciones.UseVisualStyleBackColor = true;
            this.btnCalificaciones.Click += new System.EventHandler(this.btnCalificaciones_Click);
            // 
            // btnSalir
            // 
            this.btnSalir.Location = new System.Drawing.Point(328, 468);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(128, 33);
            this.btnSalir.TabIndex = 8;
            this.btnSalir.Text = "Salir del Sistema";
            this.btnSalir.UseVisualStyleBackColor = true;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // FrmMenuPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 540);
            this.Controls.Add(this.btnSalir);
            this.Controls.Add(this.btnCalificaciones);
            this.Controls.Add(this.btnAsignaturas);
            this.Controls.Add(this.btnMatriculas);
            this.Controls.Add(this.btnDocentes);
            this.Controls.Add(this.btnEstudiantes);
            this.Controls.Add(this.cmbRol);
            this.Controls.Add(this.lblRol);
            this.Name = "FrmMenuPrincipal";
            this.Text = "FrmMenuPrincipal";
            this.Controls.SetChildIndex(this.lblRol, 0);
            this.Controls.SetChildIndex(this.cmbRol, 0);
            this.Controls.SetChildIndex(this.btnEstudiantes, 0);
            this.Controls.SetChildIndex(this.btnDocentes, 0);
            this.Controls.SetChildIndex(this.btnCalificaciones, 0);
            this.Controls.SetChildIndex(this.btnAsignaturas, 0);
            this.Controls.SetChildIndex(this.btnMatriculas, 0);
            this.Controls.SetChildIndex(this.btnSalir, 0);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblRol;
        private System.Windows.Forms.ComboBox cmbRol;
        private System.Windows.Forms.Button btnEstudiantes;
        private System.Windows.Forms.Button btnDocentes;
        private System.Windows.Forms.Button btnAsignaturas;
        private System.Windows.Forms.Button btnMatriculas;
        private System.Windows.Forms.Button btnCalificaciones;
        private System.Windows.Forms.Button btnSalir;
    }
}