using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainProject.ControlFlow.Level1
{
     class EmployeeBonus
    {
            static void Main(String[] args)
        {
            Console.WriteLine("Enter salary:");
            int salary = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter years of service:");
            int yearsOfService = Convert.ToInt32(Console.ReadLine());
            int bonus = 0;
            if (yearsOfService > 5)
            {
                bonus=(int)(salary*0.05);
                Console.WriteLine("Bonus is:" + bonus);
            }
            else
            {
                Console.WriteLine("No bonus");
            }
        }

    }
}
