using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public delegate void Del1();
public delegate int Del2(int x, int y);

namespace ConsoleAppAchivers
{
    internal class Myclass
    {
        public void Add() {
            Console.WriteLine("Add");
        }
        public void Sub()
        {
            Console.WriteLine("Sub");
        }
        public int Mul(int x, int y)
        {
            Console.WriteLine("mul");
            return 1;
        }
        public int Div(int x, int y)
        {
            Console.WriteLine("Div");
            return 1;
        }
        public int rem(int x, int y)
        {
            Console.WriteLine("rem");
            return 1;
        }
    }
}
