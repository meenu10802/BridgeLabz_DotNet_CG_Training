using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainProject.Arrays.Level1
{
    public class Factors
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Enter a number: ");
            int num = Convert.ToInt32(Console.ReadLine());
            int maxFactor = 10;
            int[] factors = new int[maxFactor];
            int index = 0;
            for (int i = 1; i <= num; i++)
            {
                if (index == maxFactor)
                {
                    maxFactor = maxFactor * 2;
                    int[] temp = new int[maxFactor];
                    for (int j = 0; j < factors.Length; j++)
                    {
                        temp[j] = factors[j];
                        factors = temp;
                    }
                }
                if (num % i == 0)
                {
                    factors[index] = i;
                    index++;
                }
            }
            for (int i = 0; i < index; i++)
            {
                Console.Write(factors[i] + " ");
            }
        }
    }
}

