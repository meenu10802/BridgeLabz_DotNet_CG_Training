using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainProject.Arrays.Level1
{
    public class FizzBuzz
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Enter number: ");
            int number = Convert.ToInt32(Console.ReadLine());
            string[] results = new string[number];
            int index = 0;
            if (number > 0)
            {
                for (int i = 1; i <= number; i++)
                {
                    if (i % 3 == 0 && i % 5 == 0)
                    {
                        results[i - 1] = "FizzBuzz";
                    }
                    else if (i % 3 == 0)
                    {
                        results[i - 1] = "Fizz";
                    }
                    else if (i % 5 == 0)
                    {
                        results[i - 1] = "Buzz";
                    }
                    else
                    {
                        results[i - 1] = i.ToString();
                    }
                }
            }
            else
            {
                Console.WriteLine("enter a positive number");
            }
            int pos = 1;
            for (int i = 0; i < number; i++)
            {
                Console.WriteLine("Position " + pos + "= " + results[i]);
                pos++;
            }
        }
    }

}
