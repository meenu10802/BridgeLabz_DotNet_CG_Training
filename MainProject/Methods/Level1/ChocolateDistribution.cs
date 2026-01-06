using System;

namespace MainProject.Methods.Level1
{
    internal class ChocolateDistribution
    {
        public static int[] FindRemainderAndQuotient(int numberOfChocolates, int numberOfChildren)
        {
            int chocolatesPerChild = numberOfChocolates / numberOfChildren;
            int remainingChocolates = numberOfChocolates % numberOfChildren;
            return new int[] { chocolatesPerChild, remainingChocolates };
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Enter number of chocolates:");
            int numberOfChocolates = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter number of children:");
            int numberOfChildren = Convert.ToInt32(Console.ReadLine());
            int[] result = FindRemainderAndQuotient(numberOfChocolates, numberOfChildren);
            Console.WriteLine($"Each child gets {result[0]} chocolates");
            Console.WriteLine($"Remaining chocolates: {result[1]}");
        }
    }
}
