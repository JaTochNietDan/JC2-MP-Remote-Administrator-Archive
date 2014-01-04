using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace JC2_MP_Remote_Administrator
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            View.frmLogin login = new View.frmLogin();

            Application.Run(login);

            if(login.net.Authed)
                Application.Run(new View.frmMain(login.a, login.net));
        }
    }
}
