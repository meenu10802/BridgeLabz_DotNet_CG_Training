using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainProject.Arrays.Level1
{
    public class TwoDArray
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Enter rows and columns: ");
            int rows = Convert.ToInt32(Console.ReadLine());
            int columns = Convert.ToInt32(Console.ReadLine());
            int[,] twoDarray = new int[rows, columns];
            Console.WriteLine("Enter values ");
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    twoDarray[i, j] = int.Parse(Console.ReadLine());
                }
            }
            int[] oneDarray = new int[rows * columns];
            int index = 0;
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    oneDarray[index] = twoDarray[i, j];
                    index++;
                }
            }
            Console.WriteLine("2D Array ");
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    Console.Write(twoDarray[i, j] + " ");
                }
                Console.WriteLine(" ");
            }
            Console.WriteLine("1D Array ");
            for (int i = 0; i < oneDarray.Length; i++)
            {
                Console.Write(oneDarray[i] + " ");
            }
        }
    }

}
