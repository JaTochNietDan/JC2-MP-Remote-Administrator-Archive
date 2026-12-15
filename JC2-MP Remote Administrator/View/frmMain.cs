using JC2_MP_Remote_Administrator.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using JC2_MP_Remote_Administrator.Controller;
using System.Reflection;

namespace JC2_MP_Remote_Administrator.View
{
    public partial class frmMain : Form
    {
        private ChatCommand cmd;
        private Network net;

        private Admin admin;

        public frmMain(Admin a, Network n)
        {
            InitializeComponent();

            cmd = new ChatCommand(this);

            admin = a;
            net = n;
        }

        private void txtChat_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtChat.Text.Length > 0 && e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;

                if (ChatCommand.IsCommand(txtChat.Text))
                    cmd.Parse(txtChat.Text);
                else
                {
                    rtbChat.AdminSay(admin, txtChat.Text);
                    if (net != null) net.Write(txtChat.Text);
                }

                txtChat.Clear();
            }
        }

        private void tabChatPlayers_Enter(object sender, EventArgs e)
        {
            txtChat.Focus();
        }
    }
}