using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC2_MP_Remote_Administrator.Model
{
    public class Player
    {
        public Color Colour { get; private set; }
        public String Name { get; private set; }
        public UInt16 ID { get; private set; }

        public Player(Color c, String n, UInt16 id)
        {
            Colour = c;
            Name = n;
            ID = id;
        }
    }
}
