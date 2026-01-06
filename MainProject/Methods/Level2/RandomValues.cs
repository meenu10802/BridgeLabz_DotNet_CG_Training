using System;

namespace MainProject.Methods.Level2
{
    class RandomValues
    {
        public int[] Generate4DigitRandomArray(int size)
        {
            Random rand = new Random();
            int[] numbers = new int[size];
            for (int i = 0; i < size; i++)
            {
                numbers[i] = rand.Next(1000, 10000);
            }
            return numbers;
        }
        public double[] FindAverageMinMax(int[] numbers)
        {
            double average = 0;
            int min = numbers[0];
            int max = numbers[0];

            foreach (int num in numbers)
            {
                average += num;
                min = Math.Min(min, num);
                max = Math.Max(max, num);
            }

            average /= numbers.Length;
            return new double[] { average, min, max };
        }
        static void Main(string[] args)
        {
            RandomValues obj = new RandomValues();
            int[] randomNumbers = obj.Generate4DigitRandomArray(5);
            double[] results = obj.FindAverageMinMax(randomNumbers);
            Console.WriteLine("Generated Numbers: ");
            foreach (int num in randomNumbers)
            {
                Console.Write(num + " ");
            }
            Console.WriteLine("\nAverage: " + results[0]);
            Console.WriteLine("Minimum: " + results[1]);
            Console.WriteLine("Maximum: " + results[2]);
        }
    }
}
