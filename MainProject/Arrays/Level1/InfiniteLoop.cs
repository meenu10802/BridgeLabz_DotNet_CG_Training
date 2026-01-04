using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainProject.Arrays.Level1
{
    class InfiniteLoop
    {
        static void Main()
        {
            Console.WriteLine("Enter numbers");
            double[] number = new double[10];
            double total = 0.0;
            int index = 0;
            while (true)
            {
                int n = Convert.ToInt32(Console.ReadLine());
                if (n <= 0|| index==10)
                {
                    break;
                }
                else
                {
                    number[index] = n;
                    index++;
                }
            }
            for(int i = 0; i <index; i++)
            {
                total += number[i];
            }
            Console.WriteLine("Total Value= " + total);
        }
    }
}