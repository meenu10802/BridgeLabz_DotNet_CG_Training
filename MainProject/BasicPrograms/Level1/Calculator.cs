using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainProject.BasicPrograms.Level1
{
    class Calculator
    {
        public static void Main(string[] args)
        {
            Console.Write("Enter first number: ");
            double number1 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter second number: ");
            double number2 = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine(
                "The addition, subtraction, multiplication and division value of 2 numbers " +
                number1 + " and " + number2 + " is " +
                (number1 + number2) + ", " +
                (number1 - number2) + ", " +
                (number1 * number2) + ", " +
                (number1 / number2)
            );
        }
    }
}
