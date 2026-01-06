using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainProject.Methods.Level2
{
    internal class SumOfNaturalNumbers
    {
        public static int RecursiveMethod(int number)
        {
            if (number == 1)
            {
                return 1;
            }
            return number + RecursiveMethod(number - 1);
           
        }
        public static int FormulaMethod(int number)
        {
            int result = number * (number + 1) / 2;
            return result;
        }
        static void Main(String[] args)
        {
            Console.WriteLine("Enter a number");
            int number = Convert.ToInt32(Console.ReadLine());
            if (number <= 0)
            {
                Console.WriteLine("Invalid input! Number must be a natural number greater than 0.");
                return;
            }
            else
            {
                Console.WriteLine("Output from recusrive method " + RecursiveMethod(number));
                Console.WriteLine("Output from formula method " + FormulaMethod(number));

            }
            //or can save the result too int recursiveSum=RecursiveMethod(number) && int formulaSum = FormulaMethod(number)
            if (RecursiveMethod(number)== FormulaMethod(number))
                Console.WriteLine("Both results are equal. Verification successful!");
            else
                Console.WriteLine("Results do not match! Something went wrong.");
        }
    }
}
