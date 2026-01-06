using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainProject.Methods.Level1
{
    internal class SumofNnumbers
    {
        public int calculateSum(int number)
        {
            int sum = 0;
            for(int i = 1; i <= number; i++)
            {
                sum += i;
            }
            return sum;
        }
        static void Main(String[] args)
        {
            Console.WriteLine("Enter a number");
            int number = Convert.ToInt32(Console.ReadLine());
            if (number <=0)
            {
                Console.WriteLine("Invalid input, Enter a natural number");
                return;
            }
            SumofNnumbers calculateobj = new SumofNnumbers();
            int sum = calculateobj.calculateSum(number);
            Console.WriteLine($"Sum of {number} numbers is {sum} ");
        }
    }
}
