using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainProject.Methods.Level1
{
    internal class WindTemperature
    {
        public double CalculateWindChill(double temperature,double windSpeed)
        {
            double windChill = 35.74 + (0.6215 * temperature)+ (0.4275 * temperature - 35.75) * Math.Pow(windSpeed, 0.16);
            return windChill;
        }
        static void Main(String[] args)
        {
            Console.WriteLine("Enter temprature");
            double temperature = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Enter wind speed");
            double windSpeed = Convert.ToDouble(Console.ReadLine());
            WindTemperature obj = new WindTemperature();
            Console.WriteLine($"The wind chill temperature is {obj.CalculateWindChill(temperature, windSpeed)}");
        }
    }
}
