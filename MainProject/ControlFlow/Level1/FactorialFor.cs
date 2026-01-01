using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainProject.ControlFlow.Level1
{
    class FactorialFor
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a number:");
            int number = int.Parse(Console.ReadLine());

            if (number >= 1)
            {
                int factorial = 1;

                for (int i = 1; i <= number; i++)
                {
                    factorial = factorial * i;
                }

                Console.WriteLine($"Factorial of {number} is {factorial}");
            }
        }
    }

}
