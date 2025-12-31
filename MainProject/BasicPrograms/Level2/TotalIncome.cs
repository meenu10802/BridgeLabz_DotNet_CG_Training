using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainProject.BasicPrograms.Level2
{
    class TotalIncome
    {
        public static void Main(string[] args)
        {
            Console.Write("Enter Salary: ");
            double salary = Convert.ToDouble(Console.ReadLine());
            Console.Write("Enter Bonus: ");
            double bonus = Convert.ToDouble(Console.ReadLine());
            double totalIncome = salary + bonus;
            Console.WriteLine("The salary is INR " + salary + " and bonus is INR " + bonus + ". Hence Total Income is INR " + totalIncome );
        }
    }
}
