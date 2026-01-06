using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainProject.Methods.Level2
{
    internal class Factors
    {
        public static int[] findFactors(int number)
        {
            int count = 0;
            for(int i = 1; i <= number; i++)
            {
                if (number % i == 0)
                {
                    count++;
                }
            }
            int[] factors = new int[count];
            int pos = 0;
            for (int i = 1; i <= number; i++){
                if (number % i == 0)
                {
                    factors[pos] = i;
                    pos++;
                }
            }
            return factors;
        }
        public static int Sum(int[] factors)
        {
            int sum = 0;
            for(int i = 0; i < factors.Length; i++)
            {
                sum += factors[i];
            }
            return sum;
        }
        public static int Product(int[] factors)
        {
            int product = 1;
            for (int i = 0; i < factors.Length; i++)
            {
                product*= factors[i];
            }
            return product;
        }
        public static double Squares(int[] factors)
        {
            double sumOfSquares= 0;
            for (int i = 0; i < factors.Length; i++)
            {
                sumOfSquares += Math.Pow(factors[i],2);
            }
            return sumOfSquares;
        }

        static void Main(String[] args)
        {
            Console.WriteLine("Enter a number");
            int number = Convert.ToInt32(Console.ReadLine());
            int[] factors = findFactors(number);
            Console.WriteLine("Factors for given number are: ");
            for (int i = 0; i < factors.Length; i++)
            {
                Console.WriteLine(factors[i]);
            }
            Console.WriteLine("Sum of factors are: " + Sum(factors));
            Console.WriteLine("Product of factors are: " + Product(factors));
            Console.WriteLine("Sum of sqaures of factors are: " + Squares(factors));


        }
    }
}
