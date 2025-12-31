using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainProject.BasicPrograms.Level1
{
    class EarthVolume
    {
        public static void Main(string[] args)
        {
            double radiusKm = 6378;
            double pi = 3.14159;

            double volumeKm = (4.0 / 3) * pi * radiusKm * radiusKm * radiusKm;
            double volumeMiles = volumeKm / (1.6 * 1.6 * 1.6);

            Console.WriteLine(
                "The volume of earth in cubic kilometers is " + volumeKm +
                " and cubic miles is " + volumeMiles
            );
        }
    }
}
