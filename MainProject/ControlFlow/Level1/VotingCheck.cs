using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainProject.ControlFlow.Level1
{
    class VotingCheck
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter age:");
            int age = int.Parse(Console.ReadLine());

            if (age >= 18)
            {
                Console.WriteLine($"The person's age is {age} and can vote.");
            }
            else
            {
                Console.WriteLine($"The person's age is {age} and cannot vote.");
            }
        }
    }
}
