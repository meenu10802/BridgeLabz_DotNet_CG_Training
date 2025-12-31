using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainProject.BasicPrograms.Level2
{
    class TravelComputationInput
    {
        public static void Main(string[] args)
        {
            Console.Write("Enter Name: ");
            string name = Console.ReadLine();

            Console.Write("Enter From City: ");
            string fromCity = Console.ReadLine();

            Console.Write("Enter Via City: ");
            string viaCity = Console.ReadLine();

            Console.Write("Enter To City: ");
            string toCity = Console.ReadLine();

            Console.Write("Enter distance from FromCity to ViaCity (miles): ");
            double fromToVia = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter distance from ViaCity to ToCity (miles): ");
            double viaToFinalCity = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter total time taken (minutes): ");
            int timeTaken = Convert.ToInt32(Console.ReadLine());

            double totalDistance = fromToVia + viaToFinalCity;

            Console.WriteLine(
                "The results of the trip are: " +
                name + ", " + totalDistance + " miles, " + timeTaken + " minutes"
            );
        }
    }
}
