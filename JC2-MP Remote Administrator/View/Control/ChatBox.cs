using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using JC2_MP_Remote_Administrator.Model;
using JC2_MP_Remote_Administrator.Resource.String;

namespace JC2_MP_Remote_Administrator.View.Control
{
    public partial class ChatBox : RichTextBox
    {
        public ChatBox()
        {
            InitializeComponent();
        }

        public void PlayerSay(Player player, string message)
        {
            AppendText("\n");
            AppendText(player.Name, player.Colour, FontStyle.Bold);
            AppendText(": " + message, ForeColor, FontStyle.Regular);
        }

        public void AdminSay(Admin admin, string message)
        {
            AppendText("\n");
            AppendText(admin.Name, Color.Red, FontStyle.Bold);
            AppendText(": " + message, ForeColor, FontStyle.Regular);
        }

        public void Print(string message, Color color)
        {
            Print(message, color, "[" + strings.Print.ToUpper() + "]");
        }

        public void Print(string message, Color color, string title)
        {
            AppendText("\n");
            AppendText(title, color, FontStyle.Bold);
            AppendText(": " + message, color, FontStyle.Regular);
        }

        public void AppendText(string message, Color color)
        {
            int start = TextLength;

            AppendText(message);

            Select(start, TextLength);

            SelectionColor = color;
        }

        public void AppendText(string message, Color color, FontStyle fontstyle)
        {
            AppendText(message, color);

            SelectionFont = new Font(
                SelectionFont.FontFamily,
                SelectionFont.Size,
                fontstyle
            );
        }

        protected override void OnLinkClicked(LinkClickedEventArgs e)
        {
            System.Diagnostics.Process.Start(e.LinkText);

            base.OnLinkClicked(e);
        }
    }
}
