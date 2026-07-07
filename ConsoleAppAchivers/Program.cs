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


            Cal c = new Cal();
            Interface1 obj1 = c;
            obj1.add();

            Interface2 obj2 = c;
            obj2.add();
        }
    }
}
