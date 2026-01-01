using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainProject.ControlFlow.Level1
{
    class NaturalNumberSum
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a number:");
            int number = int.Parse(Console.ReadLine());

            if (number >= 1)
            {
                int sum = number * (number + 1) / 2;
                Console.WriteLine($"The sum of {number} natural numbers is {sum}");
            }
            else
            {
                Console.WriteLine($"The number {number} is not a natural number");
            }
        }
    }
    }
