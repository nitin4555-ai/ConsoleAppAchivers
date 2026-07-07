using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppAchivers
{
    class ConstReadonly
    {
        // variable

        int x;

        const int y = 879;
        readonly int z;

        public ConstReadonly()
        {
            x = 345;
            z = 34;
        }

        public void M1()
        {
            x = 34;
           // z = 345;
        }
    }
}
