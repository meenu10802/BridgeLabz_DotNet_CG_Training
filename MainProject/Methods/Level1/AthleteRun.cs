using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainProject.Methods.Level1
{
    internal class AthleteRun
    {
        public double CalculateNumberOfRounds(double side1, double side2, double side3)
        {
            double perimeter = side1 + side2 + side3;
            double requiredDistanceInMeters = 5000; //since they asked input in meters
            double moreRounds = requiredDistanceInMeters / perimeter;
            return moreRounds;
        }
            static void Main(String[] args)
        {
            Console.WriteLine("Enter side 1");
            double side1 = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Enter side 2");
            double side2 = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Enter side 3");
            double side3 = Convert.ToDouble(Console.ReadLine());
            AthleteRun obj = new AthleteRun();
            Console.WriteLine($"Athelete needs to run {obj.CalculateNumberOfRounds(side1,side2,side3)} more rounds");
        }
    }
}
