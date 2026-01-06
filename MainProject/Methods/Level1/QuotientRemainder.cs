using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainProject.Methods.Level1
{
    internal class QuotientRemainder
    {
        public static int[] FindRemainderAndQuotient(int number,int divisor)
        {
            int remainder = number % divisor;
            int quotient = number / divisor;
            return new int[] { remainder, quotient };
        }
        static void Main(String[] args)
        {
            Console.WriteLine("Enter a number");
            int number = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter another number");
            int divisor = Convert.ToInt32(Console.ReadLine());
            int[] result = FindRemainderAndQuotient(number, divisor);
            Console.WriteLine($"Remainder is {result[0]} and Quotient is {result[1]} ");
        }
    }
}
