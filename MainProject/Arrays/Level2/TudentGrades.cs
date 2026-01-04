using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainProject.Arrays.Level2
{
    public class StudentGrades
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Enter number of students:");
            int n = Convert.ToInt32(Console.ReadLine());

            int[,] marks = new int[n, 3]; // or use int[][] marks = new int[n][]; both are same but need to use for loop to create 3 columns
                                            /*for (int i = 0; i < n; i++)
                                            {
                                            marks[i] = new int[3];
                                            }*/
            double[] percentage = new double[n];
            string[] grade = new string[n];
            string[] remarks = new string[n];

            for (int i = 0; i < n; i++)
            {
                Console.WriteLine("Enter marks for student " + (i + 1));

                Console.Write("Physics: ");
                marks[i, 0] = Convert.ToInt32(Console.ReadLine());
                if (marks[i, 0] < 0)
                {
                    i--;
                    continue;
                }

                Console.Write("Chemistry: ");
                marks[i, 1] = Convert.ToInt32(Console.ReadLine());
                if (marks[i, 1] < 0)
                {
                    i--;
                    continue;
                }

                Console.Write("Maths: ");
                marks[i, 2] = Convert.ToInt32(Console.ReadLine());
                if (marks[i, 2] < 0)
                {
                    i--;
                    continue;
                }
            }

            for (int i = 0; i < n; i++)
            {
                int total = marks[i, 0] + marks[i, 1] + marks[i, 2];
                percentage[i] = total / 3.0;

                if (percentage[i] >= 80)
                {
                    grade[i] = "A";
                    remarks[i] = "Level 4 - Above agency normalized standards";
                }
                else if (percentage[i] >= 70)
                {
                    grade[i] = "B";
                    remarks[i] = "Level 3 - At agency normalized standards";
                }
                else if (percentage[i] >= 60)
                {
                    grade[i] = "C";
                    remarks[i] = "Level 2 - Below but approaching agency normalized standards";
                }
                else if (percentage[i] >= 50)
                {
                    grade[i] = "D";
                    remarks[i] = "Level 1 - Well below agency normalized standards";
                }
                else if (percentage[i] >= 40)
                {
                    grade[i] = "E";
                    remarks[i] = "Level 1 - Too below agency normalized standards";
                }
                else
                {
                    grade[i] = "R";
                    remarks[i] = "Remedial standards";
                }
            }

            Console.WriteLine("\nPhy\tChem\tMath\tPercentage\tGrade\tRemarks");
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine(
                    marks[i, 0] + "\t" +
                    marks[i, 1] + "\t" +
                    marks[i, 2] + "\t" +
                    percentage[i].ToString("0.00") + "\t\t" +
                    grade[i] + "\t" +
                    remarks[i]
                );
            }
        }
    }
}
