using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainProject.Methods.Level1
{
    internal class TrignometricFunction
    {
        public static double[] CalculateTrigonometricFunctions(double angleInDegrees)
        {
            double angleInRadians = angleInDegrees * Math.PI / 180;
            double sineValue = Math.Sin(angleInRadians);
            double cosineValue = Math.Cos(angleInRadians);
            double tangentValue = Math.Tan(angleInRadians);
            return new double[] { sineValue, cosineValue, tangentValue };
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Enter angle in degrees:");
            double angleInDegrees = Convert.ToDouble(Console.ReadLine());
            double[] result = CalculateTrigonometricFunctions(angleInDegrees);
            Console.WriteLine($"Sine of {angleInDegrees}° = {result[0]}");
            Console.WriteLine($"Cosine of {angleInDegrees}° = {result[1]}");
            Console.WriteLine($"Tangent of {angleInDegrees}° = {result[2]}");
        }
    }
}
