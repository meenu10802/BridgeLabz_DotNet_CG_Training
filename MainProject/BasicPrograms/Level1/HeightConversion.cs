using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainProject.BasicPrograms.Level1
{
    class HeightConversion
    {
        public static void Main(string[] args)
        {
            Console.Write("Enter height in cm: ");
            double heightCm = Convert.ToDouble(Console.ReadLine());

            double totalInches = heightCm / 2.54;
            int feet = (int)(totalInches / 12);
            double inches = totalInches % 12;

            Console.WriteLine(
                "Your Height in cm is " + heightCm +
                " while in feet is " + feet + " and inches is " + inches
            );
        }
    }
}
