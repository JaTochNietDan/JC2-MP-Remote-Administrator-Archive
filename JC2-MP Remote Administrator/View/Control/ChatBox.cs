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
    public partial class ChatBox : System.Windows.Forms.RichTextBox
    {
        public ChatBox()
        {
            InitializeComponent();
        }

        public void PlayerSay(Player player, String message)
        {
            AppendText(player.Name, player.Colour, FontStyle.Bold);
            AppendText(": " + message + "\n", ForeColor, FontStyle.Regular);
        }

        public void Print(string message, Color color)
        {
            Print(message, color, "[" + strings.Print.ToUpper() + "]");
        }

        public void Print(string message, Color color, string title)
        {
            AppendText(title, color, FontStyle.Bold);
            AppendText(": " + message + "\n", color, FontStyle.Regular);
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
    }
}
