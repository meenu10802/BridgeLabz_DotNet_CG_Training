using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainProject.BasicPrograms.Level2
{
    class QuotientRemainder
    {
        public static void Main(string[] args)
        {
            Console.Write("Enter first number: ");
            int number1 = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter second number: ");
            int number2 = Convert.ToInt32(Console.ReadLine());
            int quotient = number1 / number2;
            int remainder = number1 % number2;
            Console.WriteLine(
                "The Quotient is " + quotient +
                " and Remainder is " + remainder +
                " of two numbers " + number1 + " and " + number2
            );
        }
    }
}
