using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainProject.Arrays.Level2
{
    public class Digits
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Enter digits: ");
            int number = Convert.ToInt32(Console.ReadLine());
            int maxDigit = 10;
            int[] arr = new int[maxDigit];
            int index = 0;
            while (number > 0)
            {
                int rem = number % 10;
                number = number / 10;
                arr[index] = rem;
                index++;
                if (index == maxDigit)
                {
                    Console.WriteLine("Digit too long");
                    break;
                }
            }
            int largest = int.MinValue;
            int secondLargest = int.MinValue;
            for (int i = 0; i < index; i++)
            {
                if (arr[i] > largest)
                {
                    largest = arr[i];
                }
            }
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] > secondLargest && arr[i] != largest)
                {
                    secondLargest = arr[i];
                }
            }
            Console.WriteLine("Largest is: " + largest);
            Console.WriteLine("Second Largest is: " + secondLargest);
        }
    }

}
