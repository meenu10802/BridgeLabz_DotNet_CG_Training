using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainProject.ControlFlow.Level1
{
    class SumUntilZero
    {
        static void Main(string[] args)
        {
            double total = 0;
            double value = 1;

            while (value != 0)
            {
                Console.WriteLine("Enter a number:");
                value = double.Parse(Console.ReadLine());
                total = total + value;
            }

            Console.WriteLine($"Total sum is {total}");
        }
    }
}
