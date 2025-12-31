using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainProject.BasicPrograms.Level1
{
    class Triangle
    {
        static void Main(String[] args)
        {
            Console.WriteLine("Enter base value of Triangle: ");
            double baseValue = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Enter height value of Triangle: ");
            double heightValue = Convert.ToDouble(Console.ReadLine());
            double areaInCm = 0.5 * baseValue * heightValue;
            double areaInches = areaInCm / (2.54 * 2.54); //area has length* breadth we need to convert both to inches
            //hence two times 2.54
            Console.WriteLine(
            "Area in square cm is " + areaInCm +
            " and in square inches is " + areaInches
        );
        }
    }
}
