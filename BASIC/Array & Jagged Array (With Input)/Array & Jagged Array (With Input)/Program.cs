using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Array___Jagged_Array__With_Input_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // ===== 1D ARRAY with input =====
            Console.WriteLine("1D Array Example:");
            int[] oneD = new int[3]; // array of size 3

            for (int i = 0; i < oneD.Length; i++)
            {
                Console.Write($"Enter element {i + 1}: ");
                oneD[i] = Convert.ToInt32(Console.ReadLine()); // user input
            }

            Console.WriteLine("1D Array Output:");
            foreach (int val in oneD)
            {
                Console.WriteLine(val);
            }

            // ===== 2D ARRAY with input =====
            Console.WriteLine("\n2D Array Example:");
            int[,] twoD = new int[2, 2]; // 2 rows, 2 columns

            for (int i = 0; i < 2; i++) // rows
            {
                for (int j = 0; j < 2; j++) // columns
                {
                    Console.Write($"Enter element at [{i},{j}]: ");
                    twoD[i, j] = Convert.ToInt32(Console.ReadLine());
                }
            }

            Console.WriteLine("2D Array Output:");
            for (int i = 0; i < 2; i++)
            {
                for (int j = 0; j < 2; j++)
                {
                    Console.Write(twoD[i, j] + " ");
                }
                Console.WriteLine(); // new line after each row
            }

            // ===== JAGGED ARRAY with input =====
            Console.WriteLine("\nJagged Array Example:");
            int[][] jagged = new int[2][]; // jagged array with 2 rows

            for (int i = 0; i < jagged.Length; i++)
            {
                Console.Write($"Enter size of row {i + 1}: ");
                int size = Convert.ToInt32(Console.ReadLine());
                jagged[i] = new int[size]; // set row size

                for (int j = 0; j < size; j++)
                {
                    Console.Write($"Enter element at [{i}][{j}]: ");
                    jagged[i][j] = Convert.ToInt32(Console.ReadLine());
                }
            }

            Console.WriteLine("Jagged Array Output:");
            for (int i = 0; i < jagged.Length; i++)
            {
                for (int j = 0; j < jagged[i].Length; j++)
                {
                    Console.Write(jagged[i][j] + " ");
                }
                Console.WriteLine();
            }
        }
    }
}
