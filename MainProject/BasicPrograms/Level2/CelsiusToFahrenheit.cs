using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainProject.BasicPrograms.Level2
{
    class CelsiusToFahrenheit
    {
        public static void Main(string[] args)
        {
            Console.Write("Enter temperature in Celsius: ");
            double celsius = Convert.ToDouble(Console.ReadLine());
            double fahrenheitResult = (celsius * 9 / 5) + 32;
            Console.WriteLine("The " + celsius + " Celsius is " + fahrenheitResult + " Fahrenheit");
        }
    }
}
