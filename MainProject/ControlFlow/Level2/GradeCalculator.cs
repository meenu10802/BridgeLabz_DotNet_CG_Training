using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainProject.ControlFlow.Level2
{
    class GradeCalculator
    {
        static void Main(string[] args)
        {
            int physics = int.Parse(Console.ReadLine());
            int chemistry = int.Parse(Console.ReadLine());
            int maths = int.Parse(Console.ReadLine());

            int total = physics + chemistry + maths;
            double percentage = total / 3.0;

            Console.WriteLine("Average Mark: " + percentage);

            if (percentage >= 80)
            {
                Console.WriteLine("Grade: A");
                Console.WriteLine("Remarks:Above agency-normalized standards");
            }
            else if (percentage >= 70)
            {
                Console.WriteLine("Grade: B");
                Console.WriteLine("Remarks:At agency-normalized standards");
            }
            else if (percentage >= 60)
            {
                Console.WriteLine("Grade: C");
                Console.WriteLine("Remarks:Below but approuching agency-normalized standards");
            }
            else if(percentage>=50)
            {
                Console.WriteLine("Grade: D");
                Console.WriteLine("Remarks: well below agency-normalized standards");
            }
            else if(percentage>=40)
            {
                Console.WriteLine("Grade: e");
                Console.WriteLine("too below agency-normalized standards");
            }
            else
            {
                Console.WriteLine("Grade: R");
                Console.WriteLine("Remarks: Remedial standards");
            }
        }
    }

}
