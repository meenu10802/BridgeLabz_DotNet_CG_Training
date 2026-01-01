using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainProject.ControlFlow.Level2
{
    class FriendsComparison
    {
        static void Main(string[] args)
        {
            int amarAge = int.Parse(Console.ReadLine());
            int akbarAge = int.Parse(Console.ReadLine());
            int anthonyAge = int.Parse(Console.ReadLine());

            double amarHeight = Convert.ToDouble(Console.ReadLine());
            double akbarHeight = Convert.ToDouble(Console.ReadLine());
            double anthonyHeight = Convert.ToDouble(Console.ReadLine());

            if (amarAge <= akbarAge && amarAge <= anthonyAge)
                Console.WriteLine("Amar is the youngest");
            else if (akbarAge <= amarAge && akbarAge <= anthonyAge)
                Console.WriteLine("Akbar is the youngest");
            else
                Console.WriteLine("Anthony is the youngest");

            if (amarHeight >= akbarHeight && amarHeight >= anthonyHeight)
                Console.WriteLine("Amar is the tallest");
            else if (akbarHeight >= amarHeight && akbarHeight >= anthonyHeight)
                Console.WriteLine("Akbar is the tallest");
            else
                Console.WriteLine("Anthony is the tallest");
        }
    }

}
