using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainProject.ControlFlow.Level2
{
    class PowerOfNumber
    {
        static void Main(string[] args)
        {
            int number = int.Parse(Console.ReadLine());
            int power = int.Parse(Console.ReadLine());
            int result = 1;

            for (int i = 1; i <= power; i++)
            {
                result = result * number;
            }

            Console.WriteLine(result);
        }
    }

}
