using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace MainProject.Methods.Level1
{
     class SimpleInterest
    {
        public double Calculate(double prinicipal,double rate,double time)
        {
            double simpleInterest = prinicipal * rate * time / 100;
            return simpleInterest;
        }
        static void Main(String[] args)
        {
            Console.WriteLine("Enter Principal Amount");
            double principal = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Enter rate of interest");
            double rate = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Enter time");
            double time = Convert.ToDouble(Console.ReadLine());
            SimpleInterest simpleInterestObject = new SimpleInterest();
            Console.WriteLine($" The Simple Interest is {simpleInterestObject.Calculate(principal, rate, time)} for Principal {principal} Rate of Interest {rate} and Time {time} ");
        }
    }
}
