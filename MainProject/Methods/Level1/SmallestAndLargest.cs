using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainProject.Methods.Level1
{
    internal class SmallestAndLargest
    {
        public static int[] FindSmallestAndLargest(int number1,int number2,int number3)
        {
            int largest = number1;
            int smallest = number1;
            if(number2>largest && number2>number2)
            {
                largest = number2;
            }
            else if(number3>largest && number3 > number2)
            {
                largest = number3;
            }
            if(number2<smallest && number2 < number3)
            {
                smallest = number2;
            }
            else if(number3<smallest && number3 < number2)
            {
                smallest = number3;
            }
            return new int[] { smallest, largest };
        }
        static void Main(String[] args)
        {
            Console.WriteLine("Enter number 1");
            int number1 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter number 2");
            int number2 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter number 3");
            int number3 = Convert.ToInt32(Console.ReadLine());
            int[] result = FindSmallestAndLargest(number1, number2, number3);
            Console.WriteLine($"Smallest number is {result[0]} and largest number is {result[1]}");

        }
    }
}
