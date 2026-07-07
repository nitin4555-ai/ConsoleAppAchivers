using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppAchivers
{
    public class Parent
    {
        protected int x, y, z;
        protected void Add()
        {
            x = 34;
            y = 45;
            z = x + y;
            Console.WriteLine("Add is:" + z);
        }
        public void sub()
        {
            x = 23;
            y = 346;
            z = x - y;
            Console.WriteLine(z);
        }
    }

    class Child : Parent
    {

        public void Mul()
        {
            Add();
            // sub();
            x = 34;
            y = 45;
            z = x * y;
            Console.WriteLine("mul is:" + z);
        }
    }
}