using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainProject.ControlFlow.Level1
{
    class NaturalSumFor
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a number:");
            int number = int.Parse(Console.ReadLine());

            if (number >= 1)
            {
                int formulaSum = number * (number + 1) / 2;
                int loopSum = 0;

                for (int i = 1; i <= number; i++)
                {
                    loopSum = loopSum + i;
                }

                Console.WriteLine($"Sum using formula: {formulaSum}");
                Console.WriteLine($"Sum using loop: {loopSum}");
            }
        }
    }
}
