using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppAchivers
{
    internal class Readline
    {
        public void test()
        {
            /*  Console.WriteLine("Enter ur Name");
              string Username = Console.ReadLine();
              Console.WriteLine($"Name is {Username}");


            // lHS==RHS

              Console.WriteLine("Enter ur Age");
              byte age = Convert.ToByte(Console.ReadLine);
              Console.WriteLine($"Name is {age}");

              sbyte sb = Convert.ToSByte(Console.ReadLine());
              int x = Convert.ToInt32(Console.ReadLine());
              float f = Convert.ToSingle(Console.ReadLine());

              sbyte sb1 = sbyte.Parse(Console.ReadLine());
              int x1 = int.Parse(Console.ReadLine());
              float f1 = float.Parse(Console.ReadLine());

              */
            //parsing tech

            // "123"

            // Convertion and Parsing tech



            string str = null;
            // int myres = Convert.ToInt32(str);
            int myres1 = int.Parse(str);
            Console.WriteLine(myres1); // error , no res , zero


            // boxing -->value --> ref & unboxing --> ref to value

            // tryparse





        }

        public void Test1()
        {
            int x = 345;
            object o = x.ToString();  // boxing
            string str = x.ToString();
            int y = (int)o; // Unboxing

            // Implct & explict
            // lower to higher 
            // higher to lower

            byte b = 233;
            int x1 = b;  // implict
            byte sb = (byte)x1;  // Explict , loss of data
        }

        public void test2()
        {
            // nullables in c#

            int? x = null;
            Nullable<byte> b = null;
            string str = null;
            int[] arr = null;

            int[] roll = { 234, 35, 645, 65, 7, 658, 678, 67 };
            // Index 0 


            int a1;  //single value 
            int? b1;  // null values
            int[] c1; // multiple values
        }
    }
}
