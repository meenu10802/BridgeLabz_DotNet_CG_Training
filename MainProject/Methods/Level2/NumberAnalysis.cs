using System;

namespace MainProject.Methods.Level2
{
    internal class NumberChecker
    {
        public static bool IsPositive(int number)
        {
            if (number >= 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public static bool IsEven(int number)
        {
            if (number % 2 == 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public static int CompareNumbers(int number1, int number2)
        {
            if (number1 > number2)
            {
                return 1;
            }
            else if (number1 == number2)
            {
                return 0;
            }
            else
            {
                return -1;
            }
        }
        static void Main(string[] args)
        {
            int[] numbers = new int[5];
            Console.WriteLine("Enter 5 numbers:");
            for (int i = 0; i < 5; i++)
            {
                numbers[i] = Convert.ToInt32(Console.ReadLine());
            }
            for (int i = 0; i < numbers.Length; i++)
            {
                if (IsPositive(numbers[i])) 
                {
                    Console.WriteLine("Number " + numbers[i] + " is positive.");
                    if (IsEven(numbers[i])) 
                    {
                        Console.WriteLine("Number " + numbers[i] + " is even.");
                    }
                    else
                    {
                        Console.WriteLine("Number " + numbers[i] + " is odd.");
                    }
                }
                else 
                {
                    Console.WriteLine("Number " + numbers[i] + " is negative.");
                }
            }
            int comparisonResult = CompareNumbers(numbers[0], numbers[4]);
            if (comparisonResult == 1)
            {
                Console.WriteLine("First element is greater than the last element.");
            }
            else if (comparisonResult == 0)
            {
                Console.WriteLine("First element is equal to the last element.");
            }
            else
            {
                Console.WriteLine("First element is less than the last element.");
            }
        }
    }
}
