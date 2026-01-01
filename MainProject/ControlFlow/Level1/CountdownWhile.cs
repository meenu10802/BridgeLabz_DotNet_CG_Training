using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainProject.ControlFlow.Level1
{
    class CountdownWhile
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter countdown number:");
            int counter = int.Parse(Console.ReadLine());

            while (counter >= 1)
            {
                Console.WriteLine(counter);
                counter--;
            }
        }
    }

}
