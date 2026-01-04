using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainProject.Arrays.Level2
{
    public class BMI
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Enter number of persons:");
            int n = Convert.ToInt32(Console.ReadLine());

            double[] heights = new double[n];
            double[] weights = new double[n];
            double[] bmi = new double[n];
            string[] status = new string[n];

            for (int i = 0; i < n; i++)
            {
                Console.WriteLine("Enter height (in meters) of person " + (i + 1) + ":");
                heights[i] = Convert.ToDouble(Console.ReadLine());

                Console.WriteLine("Enter weight (in kg) of person " + (i + 1) + ":");
                weights[i] = Convert.ToDouble(Console.ReadLine());
            }

            for (int i = 0; i < n; i++)
            {
                bmi[i] = weights[i] / (heights[i] * heights[i]);

                if (bmi[i] < 18.4)
                    status[i] = "Underweight";
                else if (bmi[i] >= 18.5 && bmi[i] <= 24.9)
                    status[i] = "Normal";
                else if (bmi[i] >= 25.0 && bmi[i] <= 39.9)
                    status[i] = "Overweight";
                else
                    status[i] = "Obese";
            }

            Console.WriteLine("Height\tWeight\tBMI\tStatus"); //horizontal tab all this will be columns
            for (int i = 0; i < n; i++)
            {                         // and its respective data will also come in column format
                Console.WriteLine( heights[i] + "\t" +weights[i] + "\t" + bmi[i].ToString("0.00") + "\t" +status[i]);
            }
        }
    }
}
