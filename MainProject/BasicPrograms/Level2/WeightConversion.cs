using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainProject.BasicPrograms.Level2
{
    class WeightConversion
    {
        public static void Main(string[] args)
        {
            Console.Write("Enter weight in pounds: ");
            double pounds = Convert.ToDouble(Console.ReadLine());
            double kilograms = pounds / 2.2;
            Console.WriteLine(
                "The weight of the person in pounds is " + pounds +
                " and in kg is " + kilograms
            );
        }
    }
}
