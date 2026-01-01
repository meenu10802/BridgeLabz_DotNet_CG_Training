using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainProject.ControlFlow.Level2
{
     class GreatestFactor
    {
        static void Main(String[] args)
        {
            Console.WriteLine("Enter a number: ");
            int number = Convert.ToInt32(Console.ReadLine());
            int greatestFactor = 1;
            for(int i = number - 1; i < number; i--)
            {
                if (number % i == 0)
                {
                    greatestFactor = i;
                    break;
                }
            }
            Console.WriteLine("Greatest Factor: " + greatestFactor);
        }
    }
}
