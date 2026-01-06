using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainProject.Methods.Level2
{
    public class StudentVoteChecker
    {
        public bool CanStudentVote(int age)
        {
            if (age < 0) return false;  
            if (age >= 18) return true; 
            return false;
        }
        static void Main(String[] args)
        {
            StudentVoteChecker obj = new StudentVoteChecker();
            int[] students = new int[10];
            Console.WriteLine("Enter students age");
            for(int i = 0; i < 10; i++)
            {
                students[i] = Convert.ToInt32(Console.ReadLine());
            }
            for(int i = 0; i < students.Length; i++)
            {
                if (obj.CanStudentVote(students[i]))
                {
                    Console.WriteLine("Student with age "+students[i]+ " can vote");
                }
                else
                {
                    Console.WriteLine("Student with age "+students[i]+" cannot vote");
                }
            }
        }
    }
}
