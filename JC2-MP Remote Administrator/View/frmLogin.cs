using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using JC2_MP_Remote_Administrator.Resource.String;

namespace JC2_MP_Remote_Administrator.View
{
    public partial class frmLogin : Form
    {
        private delegate void OnConnectResultDelegate();

        public Controller.Network net;
        public Model.Admin a;

        public frmLogin()
        {
            InitializeComponent();

            net = new Controller.Network(this);
        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            try
            {
                net.Connect(txtIP.Text, Convert.ToInt32(txtPort.Text));
                btnConnect.Enabled = false;
            }
            catch(System.FormatException ex)
            {
                MessageBox.Show(
                    ex.Message,
                    strings.Error.ToUpper(),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                btnConnect.Enabled = true;
            }
        }

        public void OnConnectResult()
        {
            if(InvokeRequired)
            {
                BeginInvoke(new OnConnectResultDelegate(OnConnectResult));
                return;
            }
            
            if(net.client.Connected)
            {
                net.BeginRead();
            }
            else
            {
                MessageBox.Show(
                    strings.CouldNotConnect,
                    strings.Error.ToUpper(),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                btnConnect.Enabled = true;
            }
        }
    }
}
