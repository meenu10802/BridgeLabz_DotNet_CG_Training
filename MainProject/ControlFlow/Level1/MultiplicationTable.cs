using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainProject.ControlFlow.Level1
{
    class MultiplicationTable
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a number:");
            int number = int.Parse(Console.ReadLine());

            for (int i = 6; i <= 9; i++)
            {
                //Console.WriteLine(number+" * "+ i + " = "+ number*i);
                Console.WriteLine($"{number} * {i} = {number * i}");
            }
        }
    }
}
