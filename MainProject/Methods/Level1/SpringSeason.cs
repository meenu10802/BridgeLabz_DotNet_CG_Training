using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainProject.Methods.Level1
{
    internal class SpringSeason
    {
        public static Boolean isSpring(int month,int day)
        {
            if ((month == 3 && day >= 20) ||
                (month == 4) ||
                (month == 5) ||
                (month == 6 && day <= 20))
            {
                return true;
            }
            return false;
        }
        static void Main(String[] args) //use dotnet run -- 4 5
        {
            Console.WriteLine("Enter month");
            int month = Convert.ToInt32(args[0]);
            Console.WriteLine("Enter day");
            int day = Convert.ToInt32(args[1]);
            if(isSpring(month,day))
            {
                Console.WriteLine("It is spring season");
            }
            else
            {
                Console.WriteLine("It is not spring season");
            }
        }
    }
}
