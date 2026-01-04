using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainProject.Arrays.Level2
{
    public class ReverseNumber
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Enter a number:");
            int number = Convert.ToInt32(Console.ReadLine());
            int temp = number;
            int count = 0;
            while (temp > 0)
            {
                count++;
                temp = temp / 10;
            }
            int[] digits = new int[count];
            temp = number;
            for (int i = 0; i < count; i++)
            {
                digits[i] = temp % 10;
                temp = temp / 10;
            }
            int[] reverseDigits = new int[count];
            int index = 0;
            for (int i = count - 1; i >= 0; i--)
            {
                reverseDigits[index] = digits[i];
                index++;
            }

            Console.Write("Reversed number: ");
            for (int i = 0; i < count; i++)
            {
                Console.Write(reverseDigits[i]);
            }
        }
    }
}
