using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainProject.Arrays.Level1
{
    public class MultiplicationTables
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Enter a number: ");
            int number = Convert.ToInt32(Console.ReadLine());
            int[] multiplicationTable = new int[10];
            int multiplier = 1;
            for (int i = 0; i < 10; i++)
            {
                multiplicationTable[i] = multiplier * number;
                multiplier++;
            }
            int display = 1;
            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine(number +" * " + display+" = " + multiplicationTable[i]);
                display++;
            }
            Console.WriteLine("");
        }
    }
}