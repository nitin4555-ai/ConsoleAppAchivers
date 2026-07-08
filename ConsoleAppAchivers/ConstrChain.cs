using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppAchivers
{
    public partial class Sample
    {
        public Sample() : this(23)
        {
            Console.WriteLine("Default");
        }
        public Sample(int x) : this("Test")
        {
            Console.WriteLine("1 int Argument:" + x);
        }
        public Sample(string x)
        {
            Console.WriteLine("string value:" + x);
        }
    }

    public class SampleChild : Sample
    {
        public SampleChild() : base(45)
        {
            Console.WriteLine("base constr");
        }
    }

    public partial class Sample
    {

    }
}
