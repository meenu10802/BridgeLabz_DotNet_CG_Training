using System;

namespace MainProject.Methods.Level2
{
    internal class YoungestAndTallest
    {
        public static int FindYoungest(int[] ages)
        {
            int minAge = ages[0];
            int index = 0;
            for (int i = 1; i < ages.Length; i++)
            {
                if (ages[i] < minAge)
                {
                    minAge = ages[i];
                    index = i;
                }
            }
            return index;
        }
        public static int FindTallest(double[] heights)
        {
            double maxHeight = heights[0];
            int index = 0;
            for (int i = 1; i < heights.Length; i++)
            {
                if (heights[i] > maxHeight)
                {
                    maxHeight = heights[i];
                    index = i;
                }
            }
            return index; 
        }
        static void Main(string[] args)
        {
            string[] friends = { "Amar", "Akbar", "Anthony" }; //to print the name using index of array
            int[] ages = new int[3];
            double[] heights = new double[3];
            Console.WriteLine("Enter ages of Amar, Akbar and Anthony:");
            for (int i = 0; i < 3; i++)
            {
                ages[i] = Convert.ToInt32(Console.ReadLine());
            }
            Console.WriteLine("Enter heights of Amar, Akbar and Anthony (in cm):");
            for (int i = 0; i < 3; i++)
            {
                heights[i] = Convert.ToDouble(Console.ReadLine());
            }
            int youngestIndex = FindYoungest(ages);
            int tallestIndex = FindTallest(heights);
            Console.WriteLine("The youngest friend is " + friends[youngestIndex] + " with age " + ages[youngestIndex]);
            Console.WriteLine("The tallest friend is " + friends[tallestIndex] + " with height " + heights[tallestIndex] + " cm");
        }
    }
}
