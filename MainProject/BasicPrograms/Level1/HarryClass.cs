using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainProject.BasicPrograms.Level1
{
    class HarryAge
    {
        public static void Main(string[] args)
        {
            int birthYear = 2000;
            int currentYear = 2024;

            int age = currentYear - birthYear;

            Console.WriteLine("Harry's age in 2024 is " + age);
        }
    }
}
