using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainProject.Arrays.Level1
{
    public class FindTable
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Enter a number");
            int number = Convert.ToInt32(Console.ReadLine());
            int[] multiplicationResult= new int[4];
            for(int i = 6; i <= 9; i++)
            {
                Console.WriteLine(number + " * " + i + " = " + number * i);
            }

        }
        }
    }
