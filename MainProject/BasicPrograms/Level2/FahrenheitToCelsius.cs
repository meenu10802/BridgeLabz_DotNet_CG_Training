using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainProject.BasicPrograms.Level2
{
    class FahrenheitToCelsius
    {
        public static void Main(string[] args)
        {
            Console.Write("Enter temperature in Fahrenheit: ");
            double fahrenheit = Convert.ToDouble(Console.ReadLine());

            double celsiusResult = (fahrenheit - 32) * 5 / 9;

            Console.WriteLine(
                "The " + fahrenheit + " Fahrenheit is " + celsiusResult + " Celsius"
            );
        }
    }
}
