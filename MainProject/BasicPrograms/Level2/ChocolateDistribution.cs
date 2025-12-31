using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainProject.BasicPrograms.Level2
{
    class ChocolateDistribution
    {
        public static void Main(string[] args)
        {
            Console.Write("Enter number of chocolates: ");
            int numberOfChocolates = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter number of children: ");
            int numberOfChildren = Convert.ToInt32(Console.ReadLine());
            int chocolatesPerChild = numberOfChocolates / numberOfChildren;
            int remainingChocolates = numberOfChocolates % numberOfChildren;
            Console.WriteLine(
                "The number of chocolates each child gets is " + chocolatesPerChild +
                " and the number of remaining chocolates is " + remainingChocolates
            );
        }
    }
}
