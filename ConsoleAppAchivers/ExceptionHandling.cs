using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppAchivers
{
    public class ExceptionHandling
    {
        public static void getRes()
        {
        a:
            try
            {
                Console.WriteLine(" Enter x: ");
                int x = Convert.ToInt32(Console.ReadLine());  //
                Console.WriteLine(" Enter y: ");
                int y = Convert.ToInt32(Console.ReadLine());  //

                int z = x / y; //

                Console.WriteLine("Print res:" + z);


                int[] arr = { 10 };
                Console.WriteLine(arr[10]);  //
            }
            catch (DivideByZeroException x)
            {
                Console.WriteLine(x.Message);
                goto a;
            }
            catch (IndexOutOfRangeException x)
            {
                Console.WriteLine(x.Message);
                goto a;
            }
            catch (Exception x)
            {
                Console.WriteLine(x.Message);
                goto a;
            }
        }
    }
}
