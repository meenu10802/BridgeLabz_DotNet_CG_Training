using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainProject.ControlFlow.Level1
{
    class DivisibleByFive
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a number:");
            int number = int.Parse(Console.ReadLine());
            if (number % 5 == 0)
            {
                Console.WriteLine($"Is the number {number} divisible by 5? Yes");
            }
            else
            {
                Console.WriteLine($"Is the number {number} divisible by 5? No");
            }
        }
    }
}
