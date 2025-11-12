using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Jagged_array
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // ----------- JAGGED 1D ARRAY EXAMPLE (Array of Arrays) -----------

            Console.Write("Enter number of rows for jagged 1D array: ");
            int rows1D = int.Parse(Console.ReadLine());

            // Declare jagged array of 1D arrays
            int[][] jagged1D = new int[rows1D][];

            // Get user input for each inner array
            for (int i = 0; i < rows1D; i++)
            {
                Console.Write($"Enter number of elements for row {i + 1}: ");
                int size = int.Parse(Console.ReadLine());

                jagged1D[i] = new int[size]; // Create inner array

                for (int j = 0; j < size; j++)
                {
                    Console.Write($"Enter element [{i}][{j}]: ");
                    jagged1D[i][j] = int.Parse(Console.ReadLine());
                }
            }

            // Print jagged 1D array
            Console.WriteLine("\nJagged 1D Array:");
            for (int i = 0; i < jagged1D.Length; i++)
            {
                Console.Write("Row " + (i + 1) + ": ");
                for (int j = 0; j < jagged1D[i].Length; j++)
                {
                    Console.Write(jagged1D[i][j] + " ");
                }
                Console.WriteLine();
            }

            // ----------- JAGGED 2D ARRAY EXAMPLE (Array of 2D Arrays) -----------

            Console.Write("\nEnter number of 2D arrays for jagged 2D array: ");
            int count2D = int.Parse(Console.ReadLine());

            // Declare jagged array of 2D arrays
            int[][,] jagged2D = new int[count2D][,];

            for (int i = 0; i < count2D; i++)
            {
                Console.WriteLine($"\nEnter rows and columns for 2D array {i + 1}:");
                Console.Write("Rows: ");
                int rows = int.Parse(Console.ReadLine());
                Console.Write("Columns: ");
                int cols = int.Parse(Console.ReadLine());

                jagged2D[i] = new int[rows, cols];

                // Input elements for each 2D array
                for (int r = 0; r < rows; r++)
                {
                    for (int c = 0; c < cols; c++)
                    {
                        Console.Write($"Enter element [{i}][{r}][{c}]: ");
                        jagged2D[i][r, c] = int.Parse(Console.ReadLine());
                    }
                }
            }

            // Print jagged 2D array
            Console.WriteLine("\nJagged 2D Array:");
            for (int i = 0; i < jagged2D.Length; i++)
            {
                Console.WriteLine($"2D Array {i + 1}:");
                int rows = jagged2D[i].GetLength(0);
                int cols = jagged2D[i].GetLength(1);

                for (int r = 0; r < rows; r++)
                {
                    for (int c = 0; c < cols; c++)
                    {
                        Console.Write(jagged2D[i][r, c] + " ");
                    }
                    Console.WriteLine();
                }
            }

        }
    }
}
