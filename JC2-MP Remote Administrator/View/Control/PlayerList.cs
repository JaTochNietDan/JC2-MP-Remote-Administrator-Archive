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

namespace JC2_MP_Remote_Administrator.View.Control
{
    public partial class PlayerList : ListView
    {
        public PlayerList()
        {
            InitializeComponent();
        }

        public void AddPlayer(Player p)
        {
            ListViewItem item = new ListViewItem(new string[] 
            { 
                p.ID.ToString(), 
                p.Name 
            });

            item.Tag = p;
            item.ForeColor = p.Colour;

            Items.Add(item);
        }
    }
}
