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

            // Offline archive preview. Never open a socket or request credentials.
            var preview = new View.frmMain(new Model.Admin("Preview", 0), null);
            preview.Text = "JC2-MP Remote Administrator (offline)";
            Application.Run(preview);
        }
    }
}
