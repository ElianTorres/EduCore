using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.IO;
using System.Text;
using System.Globalization;
using EduCore.App.Data;

namespace EduCore.App.Forms
{
    public class FrmCalificaciones : FrmBase
    {
        private readonly SesionUsuario sesion;
        private readonly ComboBox matricula=AcademicoUI.Combo();
        private readonly TextBox nombre=AcademicoUI.Texto(80);
        private readonly NumericUpDown porcentaje=new NumericUpDown{Minimum=0.01M,Maximum=100,DecimalPlaces=2,Value=20};
        private readonly NumericUpDown nota=new NumericUpDown{Minimum=0,Maximum=5,DecimalPlaces=2,Increment=0.1M};
        private readonly DateTimePicker fecha=new DateTimePicker{Format=DateTimePickerFormat.Short};
        private readonly DataGridView tabla=AcademicoUI.Tabla();
        private readonly Label total=new Label{AutoSize=true};
        private int? id;
        public FrmCalificaciones(SesionUsuario s)
        {
            sesion=s;Text="EduCore - Calificaciones";lblTitulo.Text="EduCore - Gestión de Calificaciones";
            TableLayoutPanel ed,res;AcademicoUI.CrearCuerpo(this,out ed,out res);
            matricula.DropDownWidth=650;
            AcademicoUI.Campo(ed,"Matrícula (estudiante, asignatura, periodo)",matricula);
            AcademicoUI.Campo(ed,"Nombre de la evaluación",nombre);
            AcademicoUI.Campo(ed,"Peso (%)",porcentaje);AcademicoUI.Campo(ed,"Nota (0,00 a 5,00)",nota);AcademicoUI.Campo(ed,"Fecha de evaluación",fecha);
            var botones=AcademicoUI.Barra();AcademicoUI.Fila(ed,botones);
            botones.Controls.Add(AcademicoUI.Boton("Registrar",(a,b)=>Guardar(false)));
            botones.Controls.Add(AcademicoUI.Boton("Editar",(a,b)=>Guardar(true)));
            botones.Controls.Add(AcademicoUI.Boton("Eliminar",(a,b)=>Eliminar()));
            botones.Controls.Add(AcademicoUI.Boton("Limpiar",(a,b)=>Limpiar()));
            bool lectura=s.Rol=="Estudiante";
            if(lectura){botones.Visible=false;nombre.Enabled=porcentaje.Enabled=nota.Enabled=fecha.Enabled=false;}
            AcademicoUI.Fila(ed,new Label{AutoSize=true,MaximumSize=new Size(300,0),Text=lectura?"Consulta tus evaluaciones. No puedes cambiar las notas.":"Solo se modifican notas de matrículas activas en periodos En curso. El peso total no puede superar el 100%."});
            var barra=AcademicoUI.Barra();barra.Controls.Add(AcademicoUI.Boton("Actualizar",(a,b)=>AcademicoUI.Intentar(this,Cargar),100));
            res.Controls.Add(barra,0,0);res.Controls.Add(tabla,0,1);res.Controls.Add(total,0,2);
            AcademicoUI.Columna(tabla,"NombreEvaluacion","Evaluación",230);
            AcademicoUI.Columna(tabla,"Porcentaje","Peso (%)",100,"N2");AcademicoUI.Columna(tabla,"Nota","Nota",80,"N2");AcademicoUI.Columna(tabla,"FechaEvaluacion","Fecha",110,"d");
            AcademicoUI.Llenar(matricula,RendimientoRepository.Matriculas(s),false);
            matricula.SelectedIndexChanged+=(a,b)=>AcademicoUI.Intentar(this,Cargar);
            tabla.CellClick+=(a,b)=>{if(b.RowIndex>=0) Seleccionar();};
            Cargar();
        }
        private void Limpiar(){id=null;nombre.Clear();porcentaje.Value=20;nota.Value=0;fecha.Value=DateTime.Today;tabla.ClearSelection();}
        private int Matricula(){return AcademicoUI.Elegir(matricula,"la matrícula").Id;}
        private void Cargar()
        {
            Limpiar();var m=AcademicoUI.Id(matricula);
            if(!m.HasValue){tabla.DataSource=null;total.Text="Selecciona una matrícula.";return;}
            tabla.DataSource=RendimientoRepository.Notas(sesion,m.Value);tabla.ClearSelection();
            var r=RendimientoRepository.Reporte(sesion,null,m).Rows;
            if(r.Count==0){total.Text="Sin datos.";return;}
            total.Text=string.Format("Evaluado: {0:N2}%    Acumulada: {1:N2}    Definitiva: {2}",r[0]["PorcentajeEvaluado"],r[0]["NotaAcumulada"],r[0].IsNull("NotaDefinitiva")?"Pendiente":string.Format("{0:N2}",r[0]["NotaDefinitiva"]));
        }
        private void Seleccionar()
        {
            var r=tabla.CurrentRow==null?null:tabla.CurrentRow.DataBoundItem as DataRowView;
            if(r==null)return;id=(int)r["IdCalificacion"];nombre.Text=(string)r["NombreEvaluacion"];porcentaje.Value=(decimal)r["Porcentaje"];nota.Value=(decimal)r["Nota"];fecha.Value=(DateTime)r["FechaEvaluacion"];
        }
        private void Guardar(bool editar)
        {
            AcademicoUI.Intentar(this,()=>{
                if(editar&&!id.HasValue)throw new ArgumentException("Selecciona una evaluación.");
                if(!editar&&id.HasValue)throw new ArgumentException("Pulsa Limpiar para registrar una evaluación nueva.");
                RendimientoRepository.Guardar(sesion,Matricula(),editar?id:null,nombre.Text,porcentaje.Value,nota.Value,fecha.Value);
                Cargar();MessageBox.Show(this,"Calificación guardada.");
            });
        }
        private void Eliminar()
        {
            AcademicoUI.Intentar(this,()=>{if(!id.HasValue)throw new ArgumentException("Selecciona una evaluación.");
                if(!AcademicoUI.Confirmar(this,"¿Eliminar la evaluación seleccionada?"))return;
                RendimientoRepository.Eliminar(sesion,Matricula(),id.Value);Cargar();});
        }
    }

    public class FrmReportes : FrmBase
    {
        private readonly SesionUsuario sesion;
        private readonly ComboBox periodo=AcademicoUI.Combo(),matricula=AcademicoUI.Combo();
        private readonly DataGridView tabla=AcademicoUI.Tabla();
        private readonly Label resumen=new Label{AutoSize=true,MaximumSize=new Size(300,0)};
        private DataTable datos;
        public FrmReportes(SesionUsuario s)
        {
            sesion=s;Text="EduCore - Reportes";lblTitulo.Text="EduCore - Rendimiento académico";
            TableLayoutPanel ed,res;AcademicoUI.CrearCuerpo(this,out ed,out res);
            AcademicoUI.Campo(ed,"Periodo",periodo);AcademicoUI.Campo(ed,"Matrícula",matricula);
            matricula.DropDownWidth=650;
            AcademicoUI.Llenar(periodo,AcademicoRepository.Periodos(),true);
            AcademicoUI.Llenar(matricula,RendimientoRepository.Matriculas(s),true);
            AcademicoUI.Fila(ed,AcademicoUI.Boton("Consultar",(a,b)=>AcademicoUI.Intentar(this,Cargar)));
            AcademicoUI.Fila(ed,AcademicoUI.Boton("Exportar CSV",(a,b)=>AcademicoUI.Intentar(this,Exportar),125));
            AcademicoUI.Fila(ed,resumen);
            AcademicoUI.Fila(ed,new Label{AutoSize=true,MaximumSize=new Size(300,0),Text="La nota definitiva aparece cuando se ha evaluado el 100%. La media de definitivas es simple, sin ponderar créditos."});
            res.Controls.Add(new Label{Text="Resultados por matrícula",AutoSize=true},0,0);res.Controls.Add(tabla,0,1);
            AcademicoUI.Columna(tabla,"Estudiante","Estudiante",165);AcademicoUI.Columna(tabla,"Asignatura","Asignatura",180);
            AcademicoUI.Columna(tabla,"Docente","Docente",145);AcademicoUI.Columna(tabla,"Periodo","Periodo",100);AcademicoUI.Columna(tabla,"Anio","Año",65);
            AcademicoUI.Columna(tabla,"EstadoMatricula","Estado",110);AcademicoUI.Columna(tabla,"PorcentajeEvaluado","Evaluado (%)",110,"N2");
            AcademicoUI.Columna(tabla,"NotaAcumulada","Acumulada",100,"N2");AcademicoUI.Columna(tabla,"NotaDefinitiva","Definitiva",100,"N2");
            Cargar();
        }
        private void Cargar()
        {
            datos=RendimientoRepository.Reporte(sesion,AcademicoUI.Id(periodo),AcademicoUI.Id(matricula));tabla.DataSource=datos;
            var completas=datos.AsEnumerable().Where(r=>!r.IsNull("NotaDefinitiva")&&(string)r["EstadoMatricula"]!="Cancelada").ToList();
            resumen.Text="Matrículas: "+datos.Rows.Count+"\nDefinitivas (sin canceladas): "+completas.Count+"\nPromedio: "+(completas.Count==0?"Sin definitivas":completas.Average(r=>r.Field<decimal>("NotaDefinitiva")).ToString("N2"));
        }
        private static string Csv(object v)
        {
            var s=v==DBNull.Value?"":Convert.ToString(v,CultureInfo.CurrentCulture);
            if(v is string && s.TrimStart().Length>0 && "=+-@".Contains(s.TrimStart()[0]))s="'"+s;
            return "\""+s.Replace("\"","\"\"")+"\"";
        }
        private void Exportar()
        {
            Cargar();
            using(var dlg=new SaveFileDialog{Filter="Archivo CSV|*.csv",FileName="EduCore_Rendimiento.csv",OverwritePrompt=true})
            {
                if(dlg.ShowDialog(this)!=DialogResult.OK)return;
                var columnas=tabla.Columns.Cast<DataGridViewColumn>().ToArray();
                using(var w=new StreamWriter(dlg.FileName,false,new UTF8Encoding(true)))
                {
                    w.WriteLine(string.Join(";",columnas.Select(c=>Csv(c.HeaderText))));
                    foreach(DataRow r in datos.Rows)w.WriteLine(string.Join(";",columnas.Select(c=>Csv(r[c.DataPropertyName]))));
                }
                MessageBox.Show(this,"Reporte exportado.");
            }
        }
    }

    public class FrmUsuarios : FrmBase
    {
        private readonly Label etiquetaPersona = new Label
        {
            AutoSize = true,
            Text = "Registro asociado"
        };
        private readonly SesionUsuario sesion;
        private readonly TextBox nombre=AcademicoUI.Texto(50),correo=AcademicoUI.Texto(120),clave=AcademicoUI.Texto(128);
        private readonly ComboBox rol=AcademicoUI.Combo(),persona=AcademicoUI.Combo();
        private readonly DataGridView tabla=AcademicoUI.Tabla();
        private int? id;
        public FrmUsuarios(SesionUsuario s)
        {
            sesion=s;SqlV3.Admin(s);Text="EduCore - Usuarios";lblTitulo.Text="EduCore - Gestión de Usuarios";
            TableLayoutPanel ed,res;AcademicoUI.CrearCuerpo(this,out ed,out res);
            clave.UseSystemPasswordChar=true;rol.Items.AddRange(new object[]{"Administrador","Docente","Estudiante"});
            AcademicoUI.Campo(ed,"Usuario",nombre);AcademicoUI.Campo(ed,"Correo",correo);
            AcademicoUI.Campo(ed,"Rol",rol); AcademicoUI.Fila(ed, etiquetaPersona);
            AcademicoUI.Fila(ed, persona);
            AcademicoUI.Campo(ed,"Contraseña nueva (mín. 10 caracteres)",clave);
            var b=AcademicoUI.Barra();AcademicoUI.Fila(ed,b);
            b.Controls.Add(AcademicoUI.Boton("Crear cuenta",(a,c)=>Accion(()=>{if(id.HasValue)throw new ArgumentException("Pulsa Limpiar para crear una cuenta nueva.");SeguridadRepository.Crear(sesion,nombre.Text,correo.Text,clave.Text,rol.Text,AcademicoUI.Id(persona));}),120));
            b.Controls.Add(AcademicoUI.Boton("Activar",(a,c)=>Accion(()=>SeguridadRepository.Estado(sesion,Id(),true))));
            b.Controls.Add(AcademicoUI.Boton("Desactivar",(a,c)=>Accion(()=>SeguridadRepository.Estado(sesion,Id(),false)),100));
            b.Controls.Add(AcademicoUI.Boton("Cambiar clave",(a,c)=>Accion(()=>SeguridadRepository.Restablecer(sesion,Id(),clave.Text)),125));
            b.Controls.Add(AcademicoUI.Boton("Limpiar",(a,c)=>Limpiar()));
            AcademicoUI.Fila(ed,new Label{AutoSize=true,MaximumSize=new Size(300,0),Text="Para cambiar una contraseña o estado, selecciona la cuenta en la tabla. El rol y el vínculo no se modifican."});
            res.Controls.Add(new Label{Text="Cuentas registradas",AutoSize=true},0,0);res.Controls.Add(tabla,0,1);
            AcademicoUI.Columna(tabla,"NombreUsuario","Usuario",125);AcademicoUI.Columna(tabla,"Correo","Correo",190);AcademicoUI.Columna(tabla,"Rol","Rol",125);AcademicoUI.Columna(tabla,"Persona","Persona",170);AcademicoUI.Columna(tabla,"Estado","Estado",90);
            rol.SelectedIndexChanged+=(a,c)=>AcademicoUI.Intentar(this,Vinculos);
            tabla.CellClick+=(a,c)=>{if(c.RowIndex<0)return;var r=tabla.CurrentRow.DataBoundItem as DataRowView;if(r!=null){id=(int)r["IdUsuario"];nombre.Text=(string)r["NombreUsuario"];correo.Text=(string)r["Correo"];rol.SelectedItem=r["Rol"];clave.Clear();}};
            Cargar();
        }
        private int Id(){if(!id.HasValue)throw new ArgumentException("Selecciona una cuenta.");return id.Value;}
        private void Vinculos()
        {
            switch (rol.Text)
            {
                case "Docente":
                    etiquetaPersona.Text = "Docente asociado";
                    break;

                case "Estudiante":
                    etiquetaPersona.Text = "Estudiante asociado";
                    break;

                default:
                    etiquetaPersona.Text = "No requiere registro asociado";
                    break;
            }
            persona.Enabled=rol.Text!="Administrador";
            if(!persona.Enabled){persona.DataSource=null;return;}
            var lista=rol.Text=="Docente"?AcademicoRepository.Docentes():AcademicoRepository.Estudiantes();
            AcademicoUI.Llenar(persona,lista.Where(x=>x.Habilitada).ToList(),false);
        }
        private void Limpiar(){id=null;nombre.Clear();correo.Clear();clave.Clear();rol.SelectedIndex=0;tabla.ClearSelection();}
        private void Cargar(){tabla.DataSource=SeguridadRepository.Usuarios(sesion);Limpiar();}
        private void Accion(Action a){AcademicoUI.Intentar(this,()=>{a();Cargar();MessageBox.Show(this,"Operación realizada.");});}
    }

    public class FrmPeriodos : FrmBase
    {
        private readonly SesionUsuario sesion;
        private readonly TextBox nombre=AcademicoUI.Texto(50);
        private readonly NumericUpDown anio=new NumericUpDown{Minimum=1900,Maximum=9999,Value=DateTime.Today.Year};
        private readonly DateTimePicker inicio=new DateTimePicker{Format=DateTimePickerFormat.Short},fin=new DateTimePicker{Format=DateTimePickerFormat.Short,Value=DateTime.Today.AddMonths(6)};
        private readonly ComboBox estado=AcademicoUI.Combo();
        private readonly DataGridView tabla=AcademicoUI.Tabla();
        private int? id;
        public FrmPeriodos(SesionUsuario s)
        {
            sesion=s;SqlV3.Admin(s);Text="EduCore - Periodos";lblTitulo.Text="EduCore - Periodos académicos";
            TableLayoutPanel ed,res;AcademicoUI.CrearCuerpo(this,out ed,out res);
            estado.Items.AddRange(new object[]{"Planificado","En curso","Cerrado"});
            AcademicoUI.Campo(ed,"Nombre",nombre);AcademicoUI.Campo(ed,"Año",anio);AcademicoUI.Campo(ed,"Inicio",inicio);AcademicoUI.Campo(ed,"Fin",fin);AcademicoUI.Campo(ed,"Estado",estado);
            var b=AcademicoUI.Barra();AcademicoUI.Fila(ed,b);
            b.Controls.Add(AcademicoUI.Boton("Registrar",(a,c)=>Guardar(false)));
            b.Controls.Add(AcademicoUI.Boton("Editar",(a,c)=>Guardar(true)));
            b.Controls.Add(AcademicoUI.Boton("Limpiar",(a,c)=>Limpiar()));
            AcademicoUI.Fila(ed,new Label{AutoSize=true,MaximumSize=new Size(300,0),Text="El administrador controla el estado manualmente. Las matrículas no cambian de estado automáticamente."});
            res.Controls.Add(new Label{Text="Periodos académicos",AutoSize=true},0,0);res.Controls.Add(tabla,0,1);
            AcademicoUI.Columna(tabla,"Nombre","Periodo",180);AcademicoUI.Columna(tabla,"Anio","Año",80);AcademicoUI.Columna(tabla,"FechaInicio","Desde",115,"d");AcademicoUI.Columna(tabla,"FechaFin","Hasta",115,"d");AcademicoUI.Columna(tabla,"Estado","Estado",110);
            tabla.CellClick+=(a,c)=>{if(c.RowIndex<0)return;var r=tabla.CurrentRow.DataBoundItem as DataRowView;if(r==null)return;id=(int)r["IdPeriodo"];nombre.Text=(string)r["Nombre"];anio.Value=Convert.ToDecimal(r["Anio"]);inicio.Value=(DateTime)r["FechaInicio"];fin.Value=(DateTime)r["FechaFin"];estado.SelectedItem=r["Estado"];};
            Cargar();
        }
        private void Limpiar(){id=null;nombre.Clear();anio.Value=DateTime.Today.Year;inicio.Value=DateTime.Today;fin.Value=DateTime.Today.AddMonths(6);estado.SelectedIndex=0;tabla.ClearSelection();}
        private void Cargar(){tabla.DataSource=RendimientoRepository.Periodos(sesion);Limpiar();}
        private void Guardar(bool editar)
        {
            AcademicoUI.Intentar(this,()=>{if(editar&&!id.HasValue)throw new ArgumentException("Selecciona un periodo.");if(!editar&&id.HasValue)throw new ArgumentException("Pulsa Limpiar primero.");
                if(editar&&estado.Text=="Cerrado"&&!AcademicoUI.Confirmar(this,"¿Cerrar este periodo? Ya no se podrán modificar sus notas."))return;
                RendimientoRepository.GuardarPeriodo(sesion,editar?id:null,nombre.Text,(int)anio.Value,inicio.Value,fin.Value,estado.Text);Cargar();MessageBox.Show(this,"Periodo guardado.");});
        }
    }
}
