using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppAchivers
{
    static class StaticClass
    {
        static StaticClass()
        {
            Console.WriteLine("Static constr");
        }


        /*
        static StaticClass(int x)
        {
            Console.WriteLine("Static constr");
        }
        */


        public static void m1()
        {
            Console.WriteLine("m1");
        }

        public static void m2(int x)
        {
            Console.WriteLine("m2");
        }
    }
}
