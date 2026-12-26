using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EduCore.App
{
    internal static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            while (true)
            {
                using (var login = new Forms.FrmLogin())
                {
                    if (login.ShowDialog() != DialogResult.OK) break;
                    using (var menu = new Forms.FrmMenuPrincipal(login.Sesion))
                    {
                        Application.Run(menu);
                        if (!menu.CerrarSesion) break;
                    }
                }
            }
        }
    }
}
