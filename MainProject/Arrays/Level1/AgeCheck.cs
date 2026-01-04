using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainProject.Arrays.Level1
{
     class AgeCheck
    {
        static void Main(String[] args)
        {
            int[] age = new int[10];
            for(int i=0;i<10;i++)
            {
                Console.WriteLine("Enter age:");
                age[i] = Convert.ToInt32(Console.ReadLine());
                if (age[i] <=0)
                {
                    Console.WriteLine("Invalid age");
                }
                else if(age[i] >= 18)
                {
                    Console.WriteLine("The student with the age "+ age[i]+ " can vote");
                }
                else
                {
                    Console.WriteLine("The student with the age " + age[i] + " cannot vote");
                }
            }
        }

    }
}
