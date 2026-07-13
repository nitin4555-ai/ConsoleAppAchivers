using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppAchivers
{
    public class Std
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
    }
    internal class ClassData
    {
        public void Adddata()
        {
            //Std obj= new Std();
            //    obj.Id = 1;
            //    obj.Name = "xyz";
            //    obj.Email = "xyz@yahoo.com";

            List<Std> std = new List<Std>() {
           new Std{Id=1,Name="xyz",Email="xyz@yahoo.com" },
           new Std{Id=2,Name="xyz1",Email="xyz1@yahoo.com" },
           new Std{Id=3,Name="xyz2",Email="xyz2@yahoo.com" },
           new Std{Id=4,Name="xyz3",Email="xyz3@yahoo.com" },
            };

            foreach (var item in std)
            {
                Console.WriteLine($"ID is {item.Id} Name is {item.Name} Email is {item.Email}");
            }


        }
    }
}
