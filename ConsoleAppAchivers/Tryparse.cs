using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppAchivers
{
    internal class Tryparse
    {
        public static void test()
        {
            // 1. Example of a successful parse
            string goodInput = null;



            if (int.TryParse(goodInput, out int numericResult))
            {
                Console.WriteLine($"Success! The number is {numericResult}");
                // Output: Success! The number is 42
            }
            else
            {
                Console.WriteLine("Failed to parse.");
            }
        }
    }
}
