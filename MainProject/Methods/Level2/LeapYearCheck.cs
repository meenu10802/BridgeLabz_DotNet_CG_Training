using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainProject.Methods.Level2
{
    internal class LeapYearCheck
    {
        public static bool IsLeapYear(int year)
        {
            return (year % 4 == 0 && year % 100 != 0) || (year % 400 == 0);
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a year:");
            int year = Convert.ToInt32(Console.ReadLine());
            if (year < 1582)
            {
                Console.WriteLine("Year must be 1582 or later.");
                return;
            }
            if (IsLeapYear(year))
                Console.WriteLine($"{year} is a Leap Year");
            else
                Console.WriteLine($"{year} is not a Leap Year");
        }
    }
}
