using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC2_MP_Remote_Administrator.Model
{
    public class Admin
    {
        public string Name { get; private set; }
        public int Level { get; private set; }

        public Admin(string name, int level)
        {
            Name = name;
            Level = level;
        }
    }
}
