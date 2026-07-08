using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppAchivers
{
    internal class Address
    {
        public void test()
        {
            int myNumber = 42;

            unsafe
            {
                // 1. Get the pointer to the variable
                int* addressPointer = &myNumber;

                // 2. Cast the pointer to a displayable integer format (nuint or IntPtr)
                nuint addressAsInt = (nuint)addressPointer;

                // 3. Print the address in Hexadecimal format
                Console.WriteLine($"Value: {myNumber}");
                Console.WriteLine($"Memory Address addressPointer: 0x{addressAsInt:X}");
                Console.WriteLine($"Memory Address myNumber: 0x{myNumber:X}");
            }
        }
    }
}
