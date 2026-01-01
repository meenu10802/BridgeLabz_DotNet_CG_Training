using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainProject.ControlFlow.Level2
{
    class BMICalculator
    {
        static void Main(string[] args)
        {
            double weight = Convert.ToDouble(Console.ReadLine());
            double heightCm = Convert.ToDouble(Console.ReadLine());

            double heightMeter = heightCm / 100;
            double bmi = weight / (heightMeter * heightMeter);

            Console.WriteLine("BMI: " + bmi);

            if (bmi < 18.5)
            {
                Console.WriteLine("Underweight");
            }
            else if (18.5 <= bmi && bmi <= 24.9)
            {
                Console.WriteLine("Normal");
            }
            else if (25.0 <= bmi && bmi <= 39.9)
            {
                Console.WriteLine("Overweight");
            }
            else
            {
                Console.WriteLine("Obese");
            }

        }
    }

}
