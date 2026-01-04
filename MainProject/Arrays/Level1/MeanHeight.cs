using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainProject.Arrays.Level1
{
     class MeanHeight
    {
        public static void Main(string[] args)
        {
            double[] height = new double[11];
            double sum = 0.0;
            Console.WriteLine("Enter heights of players:");
            for(int i = 0; i < 11; i++)
            {
                height[i] = Convert.ToDouble(Console.ReadLine());
            }
            for (int i = 0; i < 11; i++)
            {
                sum += height[i];
            }
            Console.WriteLine(sum / 11);
        }
    }
}
