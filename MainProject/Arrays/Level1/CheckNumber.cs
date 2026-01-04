using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainProject.Arrays.Level1
{
    class CheckNumber
    {
        public static void Main(string[] args)
        {
            int[] arr = new int[5];
            Console.WriteLine("Enter 5 numbers: ");
            for (int i = 0; i < 5; i++)
            {
                arr[i] = Convert.ToInt32(Console.ReadLine());
            }
            for (int i = 0; i < 5; i++)
            {
                if (arr[i] > 0)
                {
                    if (arr[i] % 2 == 0)
                    {
                        Console.WriteLine("It is Even number");
                    }
                    else
                    {
                        Console.WriteLine("It is odd number");
                    }
                }
                else if (arr[i] == 0)
                {
                    Console.WriteLine("Number is zero");
                }
                else
                {
                    Console.WriteLine("Number is negative");
                }
            }
        }
    }
    }
