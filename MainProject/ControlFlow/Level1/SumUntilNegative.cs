using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainProject.ControlFlow.Level1
{
    class SumUntilNegative
    {
        static void Main(string[] args)
        {
            double total = 0;

            while (true)
            {
                Console.WriteLine("Enter a number:");
                double value = double.Parse(Console.ReadLine());

                if (value <= 0)
                {
                    break;
                }

                total = total + value;
            }

            Console.WriteLine($"Total sum is {total}");
        }
    }
}
