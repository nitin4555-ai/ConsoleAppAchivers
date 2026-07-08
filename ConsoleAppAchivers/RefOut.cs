using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppAchivers
{
    public class RefOut
    {
        // ref & out

        public void call(ref int x)
        {  
            // x=10

            // x=1010101;
            // y --> 121
            Console.WriteLine("X before call:" + x);  // 10
            x = x + 10;
            Console.WriteLine("X after Call:" + x);  // 20
        }

        public void Exe()
        {
            int y = 10;
            Console.WriteLine("y before call:" + y); // 10
            call(ref y);  // call pass a value
            // y=121
            // adrress 
            Console.WriteLine("Y after Call:" + y); // 20
        }

        // out 

        public void Calculations(int x, int y,out int Add,out int sub,out int mul) 
        {
            Add = x + y;
            sub = x - y;
            mul = x * y;
        }
    }
}
