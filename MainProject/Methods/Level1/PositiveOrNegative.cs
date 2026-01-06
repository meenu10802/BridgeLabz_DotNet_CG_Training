using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainProject.Methods.Level1
{
    internal class PositiveOrNegative
    {
        public int checkNumber(int number)
        {
            if (number == 0) return 0;
            else if (number > 0) return 1;
            else
            {
                return -1;
            }
        }
        static void Main(String[] args)
        {
            Console.WriteLine("Enter a number");
            int number = Convert.ToInt32(Console.ReadLine());
            PositiveOrNegative checkObj = new PositiveOrNegative();
            int result = checkObj.checkNumber(number);
            if (result == 0)
            {
                Console.WriteLine("Number is zero, returned value is " + result);
            }
            else if (result == 1)
            {
                Console.WriteLine("Number is positive, returned value is " + result);
            }
            else
            {
                Console.WriteLine("Number is negative, returned value is " + result);
            }
        }
    }
}
