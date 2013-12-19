using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace JC2_MP_Remote_Administrator
{
    class Utility
    {
        private delegate void ThreadUIDelegate(System.Windows.Forms.Control control, string propertyName, object propertyValue);

        public static void ThreadUI(System.Windows.Forms.Control control, string propertyName, object propertyValue)
        {
            if (control.InvokeRequired)
            {
                control.Invoke(new ThreadUIDelegate(ThreadUI), new object[] { control, propertyName, propertyValue });
            }
            else
            {
                control.GetType().InvokeMember(propertyName, BindingFlags.SetProperty, null, control, new object[] { propertyValue });
            }
        }

        public static void ThreadUI(System.Windows.Forms.ToolStrip control, int index, string propertyValue)
        {
            if (control.InvokeRequired)
            {
                control.Invoke(new ThreadUIDelegate(ThreadUI), new object[] { control, index, propertyValue });
            }
            else
            {
                control.Items[index].Text = propertyValue;
            }
        }
    }
}