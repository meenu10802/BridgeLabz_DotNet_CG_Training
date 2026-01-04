using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainProject.Arrays.Level2
{
    public class DigitsRevised
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Enter digits: ");
            int number = Convert.ToInt32(Console.ReadLine());

            int maxDigit = 10;
            int[] digits = new int[maxDigit];
            int index = 0;
            while (number > 0)
            {
                if (index == maxDigit)
                {
                    maxDigit += 10;
                    int[] temp = new int[maxDigit];
                    for (int i = 0; i < digits.Length; i++)
                    {
                        temp[i] = digits[i];
                    }

                    digits = temp;
                }
                digits[index] = number % 10;
                number = number / 10;
                index++;
            }
            int largest = int.MinValue;
            int secondLargest = int.MinValue;

            for (int i = 0; i < index; i++)
            {
                if (digits[i] > largest)
                {
                    largest = digits[i];
                }
            }
            for (int i = 0; i < index; i++)
            {
                if (digits[i] > secondLargest && digits[i] != largest)
                {
                    secondLargest = digits[i];
                }
            }

            Console.WriteLine("Largest digit is: " + largest);
            Console.WriteLine("Second largest digit is: " + secondLargest);
        }
    }
}
