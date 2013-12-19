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

namespace JC2_MP_Remote_Administrator.View
{
    public partial class frmMain : Form
    {
        ChatCommand cmd;

        public frmMain()
        {
            InitializeComponent();

            cmd = new ChatCommand(this);
        }

        private void txtChat_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;

                if (ChatCommand.IsCommand(txtChat.Text))
                {
                    cmd.Parse(txtChat.Text);
                }
                else
                {
                    // Handle admin sending chat here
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
