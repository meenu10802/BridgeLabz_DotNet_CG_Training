using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainProject.Arrays.Level2
{
    class FriendsComparison
    {
        static void Main(string[] args)
        {
            string[] names = { "Amar", "Akbar", "Anthony" };
            int[] age = new int[3];
            double[] height = new double[3];
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"\nEnter details for {names[i]}:");
                Console.Write("Age: ");
                while (!int.TryParse(Console.ReadLine(), out age[i]) || age[i] <= 0)
                {
                    Console.Write("Invalid age! Enter again: ");
                }
                Console.Write("Height (in cm): ");
                while (!double.TryParse(Console.ReadLine(), out height[i]) || height[i] <= 0)
                {
                    Console.Write("Invalid height! Enter again: ");
                }
            }
            int youngestIndex = 0;
            int tallestIndex = 0;
            for (int i = 1; i < 3; i++)
            {
                if (age[i] < age[youngestIndex])
                {
                    youngestIndex = i;
                }
                if (height[i] > height[tallestIndex])
                {
                    tallestIndex = i;
                }
            }
            Console.WriteLine($"Youngest Friend : {names[youngestIndex]} (Age: {age[youngestIndex]})");
            Console.WriteLine($"Tallest Friend  : {names[tallestIndex]} (Height: {height[tallestIndex]})");
        }
    }

}
