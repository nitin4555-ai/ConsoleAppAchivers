using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppAchivers
{
    class ClassExample
    {
        int x, y, z;
        public void add()
        {
            x = 234;
            y = 34;
            z = x + y;
            Console.WriteLine("Add is:" + z);
        }
        public void sub()
        {
            x = 234;
            y = 34;
            z = x - y;
            Console.WriteLine("sub is:" + z);
        }
        public void Mul(int x, int y)
        {
            z = x * y;
            Console.WriteLine("Mul is:" + z);
        }
        public void Div(int x = 10, int y = 2)
        {
            z = x / y;
            Console.WriteLine("Div is:" + z);
        }

        public void Data(int x, params int[] y)
        {
            Console.WriteLine(x);
            Console.WriteLine(y);
        }

        public void UName(string str)
        {
            Console.WriteLine(str);

            int?[] ar = { 23, 24, 35, 345, null };
        }



    }
}
