using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainProject.Methods.Level1
{
    internal class HandShakes
    {
        public int CalculateMaximumHandshakes(int students)
        {
            int handshakes = (students * (students - 1)) / 2;
            return handshakes;
        }
        static void Main(String[] args)
        {
            Console.WriteLine("Enter Number of students");
            int students = Convert.ToInt32(Console.ReadLine());
            HandShakes handshakeCalculatorObj = new HandShakes();
            Console.WriteLine($"The maximum number of handshakes among {students} is {handshakeCalculatorObj.CalculateMaximumHandshakes(students)}");

        }
    }
}
