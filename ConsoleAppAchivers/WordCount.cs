using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppAchivers
{
    public class WordCount
    {
        public int GetCount(string FileName)
        {
            int len = 0;
            using (StreamReader reader = new StreamReader(FileName))
            {
                string words = reader.ReadToEnd();
                len = words.Length;
                Task.Delay(3000).Wait();
            }
            return len;
        }

        public void Exe()
        {
            string filename = "C:\\Users\\10097340\\OneDrive - Dover Corporation\\Desktop\\myfile.txt";
            int finalres = GetCount(filename);
            Console.WriteLine("Task 1");
            Console.WriteLine("Task 2");
            Console.WriteLine("Task 3");
            Console.WriteLine("Task 4");
            Console.WriteLine("No of Words:" + finalres); // before 3
            Console.WriteLine("Task 5");
            Console.WriteLine("Task 6");
            Console.WriteLine("Task 7");


        }

        public async Task<int> GetCount1(string FileName)
        {
            int len = 0;
            using (StreamReader reader = new StreamReader(FileName))
            {
                string words =await reader.ReadToEndAsync();
                len = words.Length;
                Task.Delay(3000).Wait();
            }
            return len;
        }

        public async  void Exe1()
        {
            string filename = "C:\\Users\\10097340\\OneDrive - Dover Corporation\\Desktop\\myfile.txt";
            Task<int> finalres = GetCount1(filename);
         
            Console.WriteLine("Task 1");
            Console.WriteLine("Task 2");
            Console.WriteLine("Task 3");
            Console.WriteLine("Task 4");
            int afterawait = await finalres;
            Console.WriteLine("No of Words:" + afterawait);
            Console.WriteLine("Task 5");
            Console.WriteLine("Task 6");
            Console.WriteLine("Task 7");


        }
    }
}
