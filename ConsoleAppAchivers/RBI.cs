using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppAchivers
{
    public class RBI
    {
        public virtual void Withdraw(int Amount)
        {
            Console.WriteLine($"RBI withdraw details {Amount}");
        }
        public virtual void Deposite(int Amount)
        {
            Console.WriteLine($"RBI Deposite details {Amount}");
        }
        public void EmpSal()
        {
            Console.WriteLine("RBI Emp sal details");
        }
    }


    public class HDFC : RBI
    {
        public override void Withdraw(int Amount)
        {
            Console.WriteLine($"HDFc withdraw details {Amount}");
        }
        public override void Deposite(int Amount)
        {
            Console.WriteLine($"HDFc Deposite details {Amount}");
        }
        public void EmpSal()
        {
            Console.WriteLine("RBI Emp sal details");
        }
    }
}
