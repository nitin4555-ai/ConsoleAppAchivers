using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppAchivers
{
    public interface Interface1
    {
        void add();
    }
    public interface Interface2
    {
        void add();
    }

    public abstract class class3
    {
        public abstract void Mul();
    }

    public class Cal : class3, Interface1, Interface2
    {
        void Interface1.add() {
            Console.WriteLine("Interface 1");
        }
        void Interface2.add() {
            Console.WriteLine("Interface 2");
        }
        public override void Mul() { }

    }
}
