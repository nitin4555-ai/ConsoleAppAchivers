using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppAchivers
{
    internal class GenMethod
    {
        public void add(int x, int y) { }  // datatype as an argument

        // generic method type as an argument

        public void M1<type1>(type1 x) {
            Console.WriteLine(x);
        }
        public void Test<type1>(type1 x)
        {
            Console.WriteLine(x);
        }
        public void Sample<type1>(type1 x)
        {
            Console.WriteLine(x);
        }

        public void M2<t1, t2>(t1 x, t2 y) {
            Console.WriteLine(x);
            Console.WriteLine(y);
        }
    }
}
