using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Targilim
{
    internal class Program
    {
        //static void Main(string[] args)
        //{
        //    while (true)
        //    {
        //        Print(11, 1);
        //        Print(5, 1);
        //        Print(8, 1);
        //    }
        //    Console.ReadLine();
        //}

        //static void Print(int color, int interval)
        //{
        //    ConsoleColor c = (ConsoleColor)color;
        //    Console.ForegroundColor = c;
        //    for (int i = 1; i <= 2; i++)
        //    {
        //        Thread.Sleep(interval);
        //        Console.Write("ofri likes femboys   ");
        //    }
        //}
        static void T1()
        {
            Student student1 = new Student()
            {
                Age = 17,
                Grades = new List<int>(),
                Id = "1234",
                Name = "alex"
            };
            Student student2 = new Student();
            student2.Id = "3346";
            student2.Name = "Daniel";
            student2.Age = 18;
            student2.Grades = new List<int>();

            List<Person> persons = new List<Person>();
            persons.Add(student1);
            persons.Add(student2);
            Teacher t1 = new Teacher()
            {
                Age = 45,
                Id = "5365",
                Name = "Roni",
                Subject = new List<string>(),
            };
            Teacher t2 = new Teacher()
            {
                Age = 34,
                Id = "777788",
                Name = "Miri",
                Subject = new List<string>(),
            };
            persons.Add(t1);
            persons.Add(t2);

            Console.WriteLine("All Study");
            foreach (Person person in persons)
            {
                if (person is IStudy)
                    Console.WriteLine(person.Name);
            }
            Console.ReadLine();
        }
        static void Main(string[] args)
        {
            Task t1 = PrintAsync(11, 50);
            Task t2 = PrintAsync(5, 50);
            Task t3 = PrintAsync(8, 50);
            Task.WaitAll(t1, t2, t3);
            Console.WriteLine();
            Console.WriteLine("I have finished");
            Console.ReadLine();
        }

        static async Task PrintAsync(int color, int interval)
        {
            ConsoleColor c = (ConsoleColor)color;
            Console.ForegroundColor = c;
            for(int i = 1; i <= 100; i++)
            {
                Console.Write("ofri likes femboys   ");
                await Task.Delay(interval);
            }
        }
    }
}
