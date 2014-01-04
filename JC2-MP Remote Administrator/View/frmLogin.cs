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

            txtIP.Text = Properties.Settings.Default.IP;
            txtPort.Text = Properties.Settings.Default.Port.ToString();
            txtUsername.Text = Properties.Settings.Default.Username;
        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            int port;

            try
            {
                port = Convert.ToInt32(txtPort.Text);
            }
            catch(System.FormatException ex)
            {
                MessageBox.Show(
                    ex.Message,
                    strings.Error.ToUpper(),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return;
            }

            net.Connect(txtIP.Text, Convert.ToInt32(txtPort.Text), txtUsername.Text, txtPassword.Text);

            SetConnecting(true);

            Properties.Settings.Default.IP = txtIP.Text;
            Properties.Settings.Default.Port = port;
            Properties.Settings.Default.Username = txtUsername.Text;

            Properties.Settings.Default.Save();
        }

        private void SetConnecting(bool b)
        {
            btnConnect.Enabled = !b;
            txtIP.Enabled = !b;
            txtUsername.Enabled = !b;
            txtPassword.Enabled = !b;
            txtPort.Enabled = !b;
        }

        public void OnConnectResult()
        {
            if(InvokeRequired)
            {
                BeginInvoke(new OnConnectResultDelegate(OnConnectResult));
                return;
            }
            
            if(net.Authed)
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

                SetConnecting(false);
            }
        }

        private void txtInputFields_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
                btnConnect_Click(sender, e);
        }
    }
}