using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Targilim
{
    public class Student : Person, IStudy
    {
        public List<int> Grades { get; set; }

        public int BirthdayYear()
        {
            return DateTime.Now.Year - this.Age;
        }

        public void TakeBooks()
        {
            Console.WriteLine(" I have taken book");
        }

        public void Write()
        {
            Console.WriteLine("Hello");
        }
    }
}
