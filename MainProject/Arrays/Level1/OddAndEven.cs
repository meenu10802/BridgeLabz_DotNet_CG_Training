using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainProject.Arrays.Level1
{
    class OddAndEven
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Enter a number");
            int number = Convert.ToInt32(Console.ReadLine());
            if (number <= 0)
            {
                Console.WriteLine("Invalid Input");
                return;
            }
            int[] oddArray = new int[number / 2 + 1];
            int[] evenArray = new int[number / 2];

            int evenPos = 0;
            int oddPos = 0;

            for (int i = 1; i <= number; i++)
            {
                if (i % 2 == 0)
                {
                    evenArray[evenPos] = i;
                    evenPos++;
                }
                else
                {
                    oddArray[oddPos] = i;
                    oddPos++;
                }
            }

            Console.WriteLine("Array of even numbers:");
            for (int i = 0; i < evenPos; i++)
            {
                Console.Write(evenArray[i] + " ");
            }

            Console.WriteLine();
            Console.WriteLine("Array of odd numbers:");
            for (int i = 0; i < oddPos; i++)
            {
                Console.Write(oddArray[i] + " ");
            }
        }
    }
}
