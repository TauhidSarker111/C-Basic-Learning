using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Array_and_jack_array
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
             
             1D Array	A single list of items	int[] arr = {1, 2, 3};
             
             2D Array	A table (rows and columns)	int[,] arr = {{1,2}, {3,4}};

             Jagged	An array of arrays (rows can vary)	int[][] arr = new int[2][];

            */

            // ===== 1D Array =====
            // A simple list of numbers (one row)
            int[] oneD = { 10, 20, 30 };

            Console.WriteLine("1D Array:");
            // Loop through each number and print it
            foreach (int value in oneD)
            {
                Console.WriteLine(value);
            }

            // ===== 2D Array =====
            // A table of numbers (2 rows and 3 columns)
            int[,] twoD = {
            { 1, 2, 3 },
            { 4, 5, 6 }
        };

            Console.WriteLine("\n2D Array:");
            // Loop through rows (i) and columns (j)
            for (int i = 0; i < 2; i++) // row loop
            {
                for (int j = 0; j < 3; j++) // column loop
                {
                    Console.Write(twoD[i, j] + " "); // print each element
                }
                Console.WriteLine(); // new line after each row
            }

            // ===== Jagged Array =====
            // A special array where each row can have different sizes
            int[][] jagged = new int[2][]; // jagged has 2 rows
            jagged[0] = new int[] { 1, 2 };       // row 0 has 2 items
            jagged[1] = new int[] { 3, 4, 5 };    // row 1 has 3 items

            Console.WriteLine("\nJagged Array:");
            // Loop through each row
            for (int i = 0; i < jagged.Length; i++)
            {
                // Loop through each item in the current row
                for (int j = 0; j < jagged[i].Length; j++)
                {
                    Console.Write(jagged[i][j] + " ");
                }
                Console.WriteLine(); // new line after each row

            }

            }
    }
}
