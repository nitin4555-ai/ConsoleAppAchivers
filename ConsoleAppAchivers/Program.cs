using System.Net.Http.Headers;
using System.Xml;

namespace ConsoleAppAchivers
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*System.Console.WriteLine("Hello, World!");

             Demo d = new Demo();
             d.Test();

             Forloop fl = new Forloop();
             fl.Test();

             Datatypes dt = new Datatypes();
             dt.Test();
            */

            // Readline r = new Readline();
            // r.test();

            //ClassExample obj = new ClassExample();
            //obj.add();
            //obj.sub();
            //obj.Mul(12, 2);
            //obj.Mul(46, 34);
            //obj.Mul(346, 43);
            //obj.Mul(y: 1, x: 2);
            //obj.Div();
            //obj.Div(12, 2);
            //obj.Data(43, 346);

            //ReturnType obj = new ReturnType();
            //obj.Add(12, 2);
            //int res = obj.sub(12, 2);//10


            // StaticMethod obj = new StaticMethod();
            // obj.Add();
            // StaticMethod.sub();

            // multipl 

            //Console.WriteLine();

            //  Constr obj = new Constr();
            //  obj.M1();

            //    StaticClass.m1();
            //   StaticClass.m2(234);


            //  PmConstr obj = new PmConstr(12);

            //  MethodOverloadcs.M1(12);


            // Parent p = new Parent();
            //   p.Add();
            //   p.sub();

            //Child c = new Child();
            //c.Add();
            //c.sub();
            //c.Mul();



            //RBI rbi = new RBI();
            //rbi.Withdraw(2334);
            //rbi.Deposite(44234);
            //rbi.EmpSal();


            //Cal c = new Cal();
            //Interface1 obj1 = c;
            //obj1.add();

            //Interface2 obj2 = c;
            //obj2.add();


            // Sample s = new Sample();

            //SampleChild s = new SampleChild();

            //Orders o = new Orders();
            //o.OrdersInv();
            //o.OrdersSales();


            //RefOut obj = new RefOut();
            //obj.Exe();

            //obj.Calculations(12,2,out int add,out int sub , out int mul);
            //Console.WriteLine(add);
            //Console.WriteLine(sub);
            //Console.WriteLine(mul);
            ////Address a = new Address();
            ////a.test();
            ///

            //  Tryparse.test();

            // ExceptionHandling.getRes();


            try
            {
                PropEx obj = new PropEx();
                obj.x_ = 34;  // paper 1
                obj.y_ = 34;  // paper 2
                obj.Add();
            }
            catch (Exception x)
            {
                Console.WriteLine(x.Message);
            }
            

        }
    }
}
