using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppAchivers
{
    public class Properties
    {
        private int x, y, z;
        public void Test()
        {
            Console.WriteLine(x);
        }
        //properties in C#
    }

    public class Properties2 : Properties
    {
        public void Add()
        {
            //x = 234;
        }
    }

}
