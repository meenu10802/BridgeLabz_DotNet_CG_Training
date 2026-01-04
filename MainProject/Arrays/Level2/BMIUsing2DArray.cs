using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainProject.Arrays.Level2
{
    public class BMIUsing2DArray
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Enter number of persons:");
            int number = Convert.ToInt32(Console.ReadLine());

            double[][] personData = new double[number][];
            string[] weightStatus = new string[number];

            for (int i = 0; i < number; i++)
            {
                personData[i] = new double[3];
                double height;
                double weight;
                Console.WriteLine("Enter height (in meters) for person " + (i + 1) + ":");
                height = Convert.ToDouble(Console.ReadLine());
                while (height <= 0)
                {
                    Console.WriteLine("Height must be positive. Enter again:");
                    height = Convert.ToDouble(Console.ReadLine());
                }
                Console.WriteLine("Enter weight (in kg) for person " + (i + 1) + ":");
                weight = Convert.ToDouble(Console.ReadLine());
                while (weight <= 0)
                {
                    Console.WriteLine("Weight must be positive. Enter again:");
                    weight = Convert.ToDouble(Console.ReadLine());
                }
                personData[i][0] = height;
                personData[i][1] = weight;
                double bmi = weight / (height * height);
                personData[i][2] = bmi;
                if (bmi < 18.4)
                    weightStatus[i] = "Underweight";
                else if (bmi >= 18.5 && bmi <= 24.9)
                    weightStatus[i] = "Normal";
                else if (bmi >= 25.0 && bmi <= 39.9)
                    weightStatus[i] = "Overweight";
                else
                    weightStatus[i] = "Obese";
            }
            Console.WriteLine("\nHeight\tWeight\tBMI\tStatus");
            for (int i = 0; i < number; i++)
            {
                Console.WriteLine(
                    personData[i][0] + "\t" +
                    personData[i][1] + "\t" +
                    personData[i][2].ToString("0.00") + "\t" +
                    weightStatus[i]
                );
            }
        }
    }
}
