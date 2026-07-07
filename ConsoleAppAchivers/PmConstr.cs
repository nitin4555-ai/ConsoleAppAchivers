using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppAchivers
{
    internal class PmConstr
    {
        public PmConstr() { // implict
            Console.WriteLine("default constr");
        }
        public PmConstr(int x)  // pm or explict
        {
            Console.WriteLine("1 int pm constr");
        }
        public PmConstr(string x)
        {
            Console.WriteLine("1 str pm constr");
        }

    }
}
