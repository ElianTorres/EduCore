using System;
using System.Drawing;
using System.Windows.Forms;
using EduCore.App.Data;

namespace EduCore.App.Forms
{
    public class FrmLogin : FrmBase
    {
        private readonly TextBox usuario=AcademicoUI.Texto(50), correo=AcademicoUI.Texto(120), clave=AcademicoUI.Texto(128), confirmar=AcademicoUI.Texto(128);
        private readonly Button entrar;
        private readonly Label aviso=new Label{AutoSize=true,MaximumSize=new Size(410,0)};
        private readonly Label lblCorreo=new Label{Text="Correo",AutoSize=true}, lblConfirmar=new Label{Text="Confirmar contraseña",AutoSize=true};
        private bool primero;
        public SesionUsuario Sesion {get;private set;}
        public FrmLogin()
        {
            Text="EduCore - Acceso"; lblTitulo.Text="EduCore - Inicio de sesión";
            ClientSize=new Size(480,440); clave.UseSystemPasswordChar=true;confirmar.UseSystemPasswordChar=true;
            var panel=new TableLayoutPanel{Location=new Point(30,70),Width=420,AutoSize=true,ColumnCount=1};
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100)); Controls.Add(panel);
            AcademicoUI.Fila(panel,aviso); AcademicoUI.Campo(panel,"Usuario",usuario);
            AcademicoUI.Fila(panel,lblCorreo);AcademicoUI.Fila(panel,correo);
            AcademicoUI.Campo(panel,"Contraseña",clave);
            AcademicoUI.Fila(panel,lblConfirmar);AcademicoUI.Fila(panel,confirmar);
            entrar=AcademicoUI.Boton("Ingresar",Entrar,180);AcademicoUI.Fila(panel,entrar);
            AcademicoUI.Fila(panel,AcademicoUI.Boton("Salir",(a,b)=>Close(),110));
            AcceptButton=entrar;
            Shown+=(a,b)=>AcademicoUI.Intentar(this,Preparar);
        }
        private void Preparar()
        {
            primero=SeguridadRepository.SinUsuarios();
            aviso.Text=primero?"Primera instalación: crea la cuenta de administrador. Conserva la contraseña.":"Ingresa con tu cuenta institucional de EduCore.";
            lblCorreo.Visible=correo.Visible=lblConfirmar.Visible=confirmar.Visible=primero;
            entrar.Text=primero?"Crear administrador":"Ingresar";
        }
        private void Entrar(object sender,EventArgs e)
        {
            AcademicoUI.Intentar(this,()=>{
                if(primero)
                {
                    if(clave.Text!=confirmar.Text) throw new ArgumentException("Las contraseñas no coinciden.");
                    SeguridadRepository.PrimerAdmin(usuario.Text,correo.Text,clave.Text);
                    primero=false; Preparar(); MessageBox.Show(this,"Cuenta creada. Ahora inicia sesión.");
                    clave.Clear();confirmar.Clear();return;
                }
                Sesion=SeguridadRepository.Entrar(usuario.Text,clave.Text);clave.Clear();
                if(Sesion==null) {MessageBox.Show(this,"Usuario o contraseña incorrectos, o cuenta inactiva.");return;}
                DialogResult=DialogResult.OK;Close();
            });
        }
    }
}
