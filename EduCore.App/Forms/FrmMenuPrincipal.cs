using System;
using System.Drawing;
using System.Windows.Forms;
using EduCore.App.Data;

namespace EduCore.App.Forms
{
    public partial class FrmMenuPrincipal : FrmBase
    {
        private SesionUsuario sesion;
        public bool CerrarSesion {get;private set;}
        public FrmMenuPrincipal() {InitializeComponent();}
        public FrmMenuPrincipal(SesionUsuario s):this()
        {
            sesion=s;lblTitulo.Text="EduCore - Panel Principal";Text="EduCore";
            ClientSize=new Size(800,590);
            cmbRol.Items.Clear();cmbRol.Items.Add(s.Rol);cmbRol.SelectedIndex=0;cmbRol.Enabled=false;
            lblRol.Text="Rol activo";
            var identidad=new Label{Text="Sesión: "+s.Nombre,AutoSize=true,Location=new Point(173,105)};Controls.Add(identidad);
            btnEstudiantes.Location=new Point(45,155); btnDocentes.Location=new Point(410,155);
            btnAsignaturas.Location=new Point(45,220);btnMatriculas.Location=new Point(410,220);
            btnCalificaciones.Location=new Point(45,285);
            foreach(var b in new[]{btnEstudiantes,btnDocentes,btnAsignaturas,btnMatriculas,btnCalificaciones}) b.Size=new Size(345,45);
            Agregar("Reportes académicos",410,285,()=>new FrmReportes(s),true);
            Agregar("Gestión de periodos",45,350,()=>new FrmPeriodos(s),s.Administrador);
            Agregar("Gestión de usuarios",410,350,()=>new FrmUsuarios(s),s.Administrador);
            var salir=AcademicoUI.Boton("Cerrar sesión",(a,b)=>{CerrarSesion=true;Close();},145);
            salir.Location=new Point(240,455);Controls.Add(salir);
            btnSalir.Location=new Point(410,455);btnSalir.Size=new Size(145,31);
            Aplicar();
        }
        private void Agregar(string texto,int x,int y,Func<Form> f,bool permitido)
        {
            var b=AcademicoUI.Boton(texto,(a,c)=>{if(permitido) Abrir(f);},345);
            b.Location=new Point(x,y);b.Height=45;b.Enabled=permitido;Controls.Add(b);
        }
        private void Aplicar()
        {
            bool admin=sesion!=null&&sesion.Administrador;
            btnEstudiantes.Enabled=btnDocentes.Enabled=btnAsignaturas.Enabled=btnMatriculas.Enabled=admin;
            btnCalificaciones.Enabled=sesion!=null;
        }
        private void cmbRol_SelectedIndexChanged(object sender,EventArgs e){Aplicar();}
        private void Abrir(Func<Form> f){AcademicoUI.Intentar(this,()=>{using(var v=f())v.ShowDialog(this);});}
        private void btnEstudiantes_Click(object sender,EventArgs e){if(sesion!=null&&sesion.Administrador)Abrir(()=>new FrmEstudiantes());}
        private void btnDocentes_Click(object sender,EventArgs e){if(sesion!=null&&sesion.Administrador)Abrir(()=>new FrmDocentes());}
        private void btnAsignaturas_Click(object sender,EventArgs e){if(sesion!=null&&sesion.Administrador)Abrir(()=>new FrmAsignaturas());}
        private void btnMatriculas_Click(object sender,EventArgs e){if(sesion!=null&&sesion.Administrador)Abrir(()=>new FrmMatriculas());}
        private void btnCalificaciones_Click(object sender,EventArgs e){if(sesion!=null)Abrir(()=>new FrmCalificaciones(sesion));}
        private void btnSalir_Click(object sender,EventArgs e){Close();}
    }
}
