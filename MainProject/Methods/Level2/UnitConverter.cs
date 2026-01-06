using System;

namespace MainProject.Methods.Level2
{
    internal class BMI
    {
        public static void CalculateBMI(double[,] teamData)
        {
            for (int i = 0; i < teamData.GetLength(0); i++)
            {
                double weight = teamData[i, 0];
                double heightInCm = teamData[i, 1];
                double heightInM = heightInCm / 100;
                double bmi = weight / (heightInM * heightInM);
                teamData[i, 2] = bmi;
            }
        }

        public static string[] GetBMIStatus(double[,] teamData)
        {
            string[] status = new string[teamData.GetLength(0)];

            for (int i = 0; i < teamData.GetLength(0); i++)
            {
                double bmi = teamData[i, 2];
                if (bmi < 18.5)
                {
                    status[i] = "Underweight";
                }
                else if (bmi >= 18.5 && bmi <= 24.9)
                {
                    status[i] = "Normal";
                }
                else if (bmi >= 25.0 && bmi <= 39.9)
                {
                    status[i] = "Overweight";
                }
                else
                {
                    status[i] = "Obese";
                }
            }

            return status;
        }

        static void Main(string[] args)
        {
            double[,] teamData = new double[10, 3];

            Console.WriteLine("Enter the weight (in kg) and height (in cm) for each person:");

            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine($"Person {i + 1}:");

                Console.Write("Weight (in kg): ");
                teamData[i, 0] = Convert.ToDouble(Console.ReadLine());

                Console.Write("Height (in cm): ");
                teamData[i, 1] = Convert.ToDouble(Console.ReadLine());
            }

            CalculateBMI(teamData);

            string[] status = GetBMIStatus(teamData);

            Console.WriteLine("\nBMI Report for Team Members:");
            Console.WriteLine("---------------------------------------------------");
            Console.WriteLine("Person | Weight (kg) | Height (cm) | BMI   | Status");
            Console.WriteLine("---------------------------------------------------");

            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine($"Person {i + 1} | {teamData[i, 0]} kg    | {teamData[i, 1]} cm     | {teamData[i, 2]:0.00} | {status[i]}");
            }
        }
    }
}
