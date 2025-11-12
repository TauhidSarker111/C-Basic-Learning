using System;

class Program
{
    static void Main()
    {
        // === Jagged Array with Different Row Sizes ===
        Console.WriteLine("=== Jagged Array (Different Column Sizes, 3 Rows) ===");
        int[][] jagged1 = new int[3][]; // Fixed 3 rows

        for (int i = 0; i < 3; i++)
        {
            Console.Write($"Enter number of columns for row {i}: ");
            int cols = Convert.ToInt32(Console.ReadLine());

            jagged1[i] = new int[cols];
            for (int j = 0; j < cols; j++)
            {
                Console.Write($"Enter jagged1[{i}][{j}]: ");
                jagged1[i][j] = Convert.ToInt32(Console.ReadLine());
            }
        }

        // Display jagged1
        Console.WriteLine("\nOutput of Jagged Array 1:");
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < jagged1[i].Length; j++)
            {
                Console.Write(jagged1[i][j] + " ");
            }
            Console.WriteLine();
        }

        // === 2D-like Jagged Array with 3 Rows and Same Columns ===
        Console.WriteLine("\n=== 2D-like Jagged Array (3 Rows, Same Columns) ===");
        Console.Write("Enter number of columns for each row: ");
        int sameCols = Convert.ToInt32(Console.ReadLine());

        int[][] jagged2D = new int[3][]; // Fixed 3 rows

        for (int i = 0; i < 3; i++)
        {
            jagged2D[i] = new int[sameCols];
            for (int j = 0; j < sameCols; j++)
            {
                Console.Write($"Enter jagged2D[{i}][{j}]: ");
                jagged2D[i][j] = Convert.ToInt32(Console.ReadLine());
            }
        }

        // Display jagged2D
        Console.WriteLine("\nOutput of 2D-like Jagged Array:");
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < jagged2D[i].Length; j++)
            {
                Console.Write(jagged2D[i][j] + " ");
            }
            Console.WriteLine();
        }

        Console.WriteLine("\nProgram Finished.");
    }
}
