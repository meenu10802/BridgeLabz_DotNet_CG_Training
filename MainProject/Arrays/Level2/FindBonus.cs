using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainProject.Arrays.Level2
{
    public class FindBonus
    {
        public static void Main(string[] args)
        {
            int emp = 10;
            double[] salary = new double[emp];
            double[] yearsOfService = new double[emp];
            double[] newSalary = new double[emp];
            double[] bonusAmount = new double[emp];
            double totalBonus = 0.0;
            double totalNewSalary = 0.0;
            double totalOldSalary = 0.0;
            for (int i = 0; i < emp; i++)
            {
                Console.WriteLine($"\nEnter details for Employee {i + 1}:");
                Console.Write("Salary: ");
                if (!double.TryParse(Console.ReadLine(), out salary[i]) || salary[i] <= 0)
                {
                    Console.WriteLine("Invalid salary! Please enter again.");
                    i--;
                    continue;
                }
                Console.Write("Years of Service: ");
                if (!double.TryParse(Console.ReadLine(), out yearsOfService[i]) || yearsOfService[i] < 0)
                {
                    Console.WriteLine("Invalid years of service! Please enter again.");
                    i--;
                    continue;
                }
            }
            for (int i = 0; i < emp; i++)
            {
                if (yearsOfService[i] > 5)
                    bonusAmount[i] = 0.05 * salary[i];
                else
                    bonusAmount[i] = 0.02 * salary[i];

                newSalary[i] = salary[i] + bonusAmount[i];
                totalBonus += bonusAmount[i];
                totalNewSalary += newSalary[i];
                totalOldSalary += salary[i];
            }
            Console.WriteLine(" ");
            Console.WriteLine($"Total Old Salary   : {totalOldSalary}");
            Console.WriteLine($"Total Bonus Paid   : {totalBonus}");
            Console.WriteLine($"Total New Salary   : {totalNewSalary}");
        }
    }
}
