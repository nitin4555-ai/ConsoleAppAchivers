using MathOps;
using System.Net.Http.Headers;
using System.Xml;

namespace ConsoleAppAchivers
{
    internal class Program
    {
        static async Task Main(string[] args)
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


            //try
            //{
            //    PropEx obj = new PropEx();
            //    obj.x_ = 34;  // paper 1
            //    obj.y_ = 34;  // paper 2
            //    obj.Add();
            //}
            //catch (Exception x)
            //{
            //    Console.WriteLine(x.Message);
            //}

            //MathCal.Add(12, 2);

            // generics 

            //GenMethod obj = new GenMethod();
            //obj.add(234, 45);


            //obj.M1<int>(3);
            //obj.M1<string>("hi");
            //obj.M1<bool>(true);
            //obj.Test<int>(234);
            //obj.Test<string>("hi");

            //obj.M2<int, int>(123, 235);
            //obj.M2<string, bool>("HI", true);

            // collections 


            //GenClass<int> type = new GenClass<int>();  // has been by microsoft
            //type.M1(234);
            //type.M2(234);
            //type.M3(234);
            //type.M4(234);

            //   CollectionsExamples obj = new CollectionsExamples();
            //   obj.Ex3();

            //ClassData obj = new ClassData();
            //obj.Adddata();

            // Myclass obj = new Myclass();


            //// single cast

            //Del1 d1 = new Del1(obj.Add);
            //d1.Invoke();
            //Del1 d2 = new Del1(obj.Sub);
            //d2.Invoke();



            ////multi cast
            //Del2 d3 = new Del2(obj.Mul);
            //d3 += new Del2(obj.Div);
            //d3 -= new Del2(obj.rem);
            //d3.Invoke(12, 2);

            //Mydel obj = delegate ()
            //{
            //    Console.WriteLine("my unnmed funtion");
            //};
            //obj.Invoke();

            //Mydel obj1 = () =>
            //{
            //    Console.WriteLine("Annomous fun");
            //};
            //obj1.Invoke();


            //Products p = new Products();
            //p.ProductsInventory();
            //p.ProductsSales();
            //p.ProductsSales1();
            //p.ProductsSales2();

            //MultiThreading m = new MultiThreading();


            //Thread t = new Thread(m.M1);
            //Thread t1 = new Thread(m.M2);
            //t.Start();
            //t1.Start();

            // WordCount obj = new WordCount();
            //obj.Exe();

            // Task t = new Task(obj.Exe1);
            // t.Start();
            // t.Wait();

            // Console.ReadLine();



            LINQ obj = new LINQ();
            obj.test();
        }
    }
}
