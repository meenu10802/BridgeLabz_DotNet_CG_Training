using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainProject.BasicPrograms.Level1
{
    class FeeDiscountInput
    {
        public static void Main(string[] args)
        {
            Console.Write("Enter Fee: ");
            double fee = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter Discount Percentage: ");
            double discountPercent = Convert.ToDouble(Console.ReadLine());

            double discountAmount = fee * discountPercent / 100;
            double finalFee = fee - discountAmount;

            Console.WriteLine(
                "The discount amount is INR " + discountAmount +
                " and final discounted fee is INR " + finalFee
            );
        }
    }
}
