using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppAchivers
{
    public class Users
    {
        public int ID { get; set; }
        public string uname { get; set; }
        public string Email { get; set; }
        public int Age { get; set; }
        public string gender { get; set; }
    }
    internal class LINQ
    {
        public void test()
        {
            int[] arr = { 23, 435, 345, 23, 435, 345, 4623, 435, 345, 46, 5, 756, 76, 867, 8797, 34, 545, 64, 65, 75, 7 };

            List<int> list = new List<int>() { 234, 456, 57, 5, 68, 678, 6, 9, 9, 43, 6, 6 };
            object[] obj = { 234, 345, 456, 234.345, 45.45, 45.56, "Hi", "Test", true, false };
            List<Users> users = new List<Users>() {
            new Users{ ID=1,uname="Raj",Email="Raj@yahoo.com",Age=22,gender="Male"},
            new Users{ ID=2,uname="Sam",Email="sam@yahoo.com",Age=33,gender="Female"},
            new Users{ ID=3,uname="Ash",Email="ash@yahoo.com",Age=22,gender="Femle"},
            new Users{ ID=4,uname="Test",Email="test@yahoo.com",Age=34,gender="Male"},
            };

            // Select * from tblname
            // Select ID ,name from tblname

            //Linq syntax



            var result = from s in arr select s;
            var res = from s in arr where s < 50 select s;


            var login = from s in users select s;
            var login1 = from s in users where s.Age > 30 select s;
            var login2 = from s in users where s.gender == "Male" select s;
            var login3 = from s in users where s.uname == "Raj" && s.Email == "Raj@yahoo.com" select s;

            var x1 = from s in users select new Users { ID = s.ID, uname = s.uname };


            var x2 = obj.OfType<string>();

            var x3 = arr.Distinct(); // method syntax
            var x4 = (from s in arr select s).Distinct();  // query syntax

            var max = (from s in arr select s).Max();

            foreach (var item in x1)
            {
                //  Console.WriteLine($"Id is {item.ID} name is {item.uname} Email is {item.Email} Age is {item.Age} Gender is {item.gender}");
            }

            foreach (var item in x3)
            {
                // Console.WriteLine(item);
            }

            //Console.WriteLine(max);

            int[] arr1 = { 23, 50, 435, 345, 23, 435, 345, 4623, 435, 345, 46, 5, 756, 76, 867, 8797, 34, 545, 64, 65, 75, 7 };
            int[] arr2 = { 12 };

            var first = (from s in arr1 select s).First();
            var firstby = (from s in arr1 select s).First(x => x > 50);
            var firstbyNovalue = (from s in arr2 select s).FirstOrDefault();

            var last = (from s in arr1 select s).Last();
            var lastby = (from s in arr1 select s).First(x => x > 50);


            var single = (from s in arr1 select s).Single(x => x == 50);

            //take take while

            // Console.WriteLine(single);
            int[] arrdata = { 23, 50, 435, 345, 23, 435, 345, 4623, 435, 345, 46, 5, 756, 76, 867, 8797, 34, 545, 64, 65, 75, 7 };

            var take = (from s in arr1 select s).Take(5);
            var takewhile = (from s in arrdata select s).TakeWhile(x => x >= 50);
            var skip = (from s in arr1 select s).Skip(5);
            var skipwhile = (from s in arrdata select s).SkipWhile(x => x > 55);


            // all any contains --> T/F

            var all = (from s in arrdata select s).All(x => x > 0);
            var any = (from s in arrdata select s).Any(x => x < -50);
            var contains = (from s in arrdata select s).Contains(50);
            Console.WriteLine(contains);
            foreach (var item in skipwhile)
            {
                //Console.WriteLine(item);
            }
        }
    }
}
