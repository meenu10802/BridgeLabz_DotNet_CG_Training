using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainProject.ControlFlow.Level3
{
    class ArmstrongChecker
    {
        static void Main(string[] args)
        {
            int number = int.Parse(Console.ReadLine());
            int originalNumber = number;
            int sum = 0;

            while (number != 0)
            {
                int digit = number % 10;
                sum += digit * digit * digit;
                number = number / 10;
            }

            if (sum == originalNumber)
                Console.WriteLine("Armstrong Number");
            else
                Console.WriteLine("Not an Armstrong Number");
        }
    }
}
