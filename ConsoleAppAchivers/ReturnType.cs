using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppAchivers
{
    class ReturnType
    {
        public void Add(int x,int y) {
            int z = x + y;
            Console.WriteLine("Add is :"+z);

        }
        public int sub(int x, int y)
        {
            int z = x - y;
            Console.WriteLine("sub is :" + z);
            return z;
        }
    }
}
