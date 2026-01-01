using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainProject.ControlFlow.Level2
{
    class DigitCounter
    {
        static void Main(string[] args)
        {
            int number = int.Parse(Console.ReadLine());
            int count = 0;

            while (number != 0)
            {
                number /= 10;
                count++;
            }

            Console.WriteLine(count);
        }
    }
}
