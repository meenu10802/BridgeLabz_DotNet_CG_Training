using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainProject.Arrays.Level2
{
    public class DigitFrequency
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

            int[] frequency = new int[10];

            for (int i = 0; i < count; i++)
            {
                frequency[digits[i]]++;
            }

            Console.WriteLine("Digit\tFrequency");
            for (int i = 0; i < 10; i++)
            {
                if (frequency[i] > 0)
                {
                    Console.WriteLine(i + "\t" + frequency[i]);
                }
            }
        }
    }
}
