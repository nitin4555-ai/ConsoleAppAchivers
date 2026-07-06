using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppAchivers
{
    internal class Datatypes
    {
        public void Test()
        {
            // Integer , Floting , Bool ,Str ,char , datetime
            // Integer 0-9
            // 8 diff
            // Byte short int long
            // 1 2 4 8
            // 1 byte = 8 bit --> 0-255
            // byte 2 categiroes
            // signed unsigned
            // +- +
            byte b = 255;
            sbyte sb = 127;

            // float 
            // float double decimal 0.00


            float f = 34.33f;
            double d = 54.45;
            decimal dm = 34.54m;

            Console.WriteLine(f);

            char c= 'a';

            string str = "hi hello";


            bool status = true;

            // other datatypes
            // var dynamic & object

            //compile 
            var v1 = 43;
            v1 = 346;
            v1 = 34546;
           // v1 = "";
            var v2 = "hi";
            var v3 = 34.45;
            var v4 = true;
            var v5 = 345456;


            // runtime
            dynamic d1 = 346;
            d1 = 34.346;
            d1 = "test";
            dynamic d2 = "test";
            dynamic d3 = 235.3;
            dynamic d4 = true;
            dynamic d5 = 4535;


            //runtime
            object o1 = 24;
            o1 = "test";
            o1 = true;
            object o2 = "test";
            object o3 = 4554.45;
            object o4 = true;
            object o5 = 34556;

            object res = (int)o1 + (int)o5;


            string values1 = "342";
            string values2 = "342";
            string result = values1 + values2;
            Console.WriteLine(result);


           
            


        }
    }
}
