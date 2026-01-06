using System;

namespace MainProject.Methods.Level2
{
    internal class Quadratic
    {
        public static double[] FindRoots(double a, double b, double c)
        {
            double delta = Math.Pow(b, 2) - 4 * a * c;
            if (delta > 0)
            {
                double root1 = (-b + Math.Sqrt(delta)) / (2 * a);
                double root2 = (-b - Math.Sqrt(delta)) / (2 * a);
                return new double[] { root1, root2 };
            }
            else if (delta == 0)
            {
                double root = -b / (2 * a);
                return new double[] { root };
            }
            else
            {
                return new double[0];
            }
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Enter values for a, b, and c:");

            double a = Convert.ToDouble(Console.ReadLine());
            double b = Convert.ToDouble(Console.ReadLine());
            double c = Convert.ToDouble(Console.ReadLine());

            double[] roots = FindRoots(a, b, c);

            if (roots.Length == 0)
            {
                Console.WriteLine("No real roots.");
            }
            else if (roots.Length == 1)
            {
                Console.WriteLine("One root: " + roots[0]);
            }
            else
            {
                Console.WriteLine("Roots: " + roots[0] + " and " + roots[1]);
            }
        }
    }
}
