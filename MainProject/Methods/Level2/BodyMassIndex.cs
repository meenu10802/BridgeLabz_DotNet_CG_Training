using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainProject.Methods.Level2
{
    internal class BodyMassIndex
    {
        public static double CalculateBMI(double weight, double height)
        {
            height /= 100; // Convert cm to meters
            return weight / (height * height);
        }

        public static string GetBMIStatus(double bmi)
        {
            if (bmi < 18.4) return "Underweight";
            if (bmi >= 18.5 && bmi <= 24.9) return "Normal";
            if (bmi >= 25.0 && bmi <= 39.9) return "Overweight";
            return "Obese";
        }

        static void Main(string[] args)
        {
            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine($"Enter weight (kg) for person {i + 1}: ");
                double weight = Convert.ToDouble(Console.ReadLine());

                Console.WriteLine($"Enter height (cm) for person {i + 1}: ");
                double height = Convert.ToDouble(Console.ReadLine());

                double bmi = CalculateBMI(weight, height);
                string status = GetBMIStatus(bmi);

                Console.WriteLine($"Person {i + 1} - Weight: {weight} kg, Height: {height} cm, BMI: {bmi:F2}, Status: {status}");
            }
        }
    }
}
