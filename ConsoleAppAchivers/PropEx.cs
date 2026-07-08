using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppAchivers
{
    internal class PropEx
    {
        private int x;
        public int x_
        {
            get { return x; }
            set
            {
                if (value > 50 )
                {
                    throw new ArgumentOutOfRangeException("Value is in corect");
                }
                else
                { 
                    x = value; 
                }

            }
        }

        private int y;
        public int y_
        {
            get { return y; }
            set {
                if (value > 50)
                {
                    throw new ArgumentOutOfRangeException("Value is in corect");
                }
                else
                {
                    y = value;
                }
            }
        }


        public void Add()
        {
            int z = x + y;
            Console.WriteLine(z);
        }

    }
}
