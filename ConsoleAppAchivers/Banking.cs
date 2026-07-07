using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppAchivers
{
    public abstract class Banking
    {
        public abstract void Withdraw();
        public abstract void Deposite();


    }
    public class SBI : Banking
    {
        public override void Withdraw() { }
        public override void Deposite() { }
    }
}
