using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppAchivers
{
    internal class CollectionsExamples
    {
        // array --> 
        // homogen , size , DSA

        // Collections --> dynmaic array --> len is not fixed
        // pre define class,  method
        // Generic , Non generic


        public void Ex1() {
            List<int> list = new List<int>();
            list.Add(123);
            list.Add(2345);
            list.Add(123);
            list.Add(123454353);
            list.Add(18723);
            list.Add(154623);
            list.Add(1623);
            list.Add(34);
            list.Add(1345); list.Add(123);
            list.Add(2345);
            list.Add(123);
            list.Add(123454353);
            list.Add(18723);
            list.Add(154623);
            list.Add(1623);
            list.Add(34);
            list.Add(1345);
            list.Add(567);
            list.Add(567);
            list.Add(56);
            list.Add(54);
            list.Add(6867);
            list.Add(678);
            list.Add(678);
            list.Add(678);
            list.Add(67);
            list.Add(768);
            list.Add(123);
            list.Remove(123);
            list.RemoveAt(1);
            list.Insert(0, 121);
            

            foreach (int item in list) {
                Console.WriteLine(item);
            }
      

  


        }

        public void Ex2() {
            HashSet<int> hash = new HashSet<int>();
            hash.Add(123);
            hash.Add(45);
            hash.Add(567);
            hash.Add(67);
            hash.Add(8687);
            hash.Add(123);
            hash.Add(123);
            hash.Add(123);
       
            foreach (var item in hash)
            {
                Console.WriteLine(item);
            }
        }
        public void Ex3()
        {
            SortedSet<int> sorted = new SortedSet<int>();
            sorted.Add(123);
            sorted.Add(45);
            sorted.Add(567);
            sorted.Add(67);
            sorted.Add(8687);
            sorted.Add(123);
            sorted.Add(123);
            sorted.Add(123);

            foreach (var item in sorted)
            {
                Console.WriteLine(item);
            }
        }

    }
}
