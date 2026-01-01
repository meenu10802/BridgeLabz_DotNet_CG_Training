using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainProject.ControlFlow.Level3
{
    class HarshadChecker
    {
        static void Main(string[] args)
        {
            int number = int.Parse(Console.ReadLine());
            int originalNumber = number;
            int sum = 0;

            while (number != 0)
            {
                sum += number % 10;
                number /= 10;
            }

            if (originalNumber % sum == 0)
                Console.WriteLine("Harshad Number");
            else
                Console.WriteLine("Not a Harshad Number");
        }
    }
}
