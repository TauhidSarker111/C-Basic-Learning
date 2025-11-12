using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Matrix_multiplication
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Matrix Multipication");


            Console.Write("1st Matrix Row:");

            int a = Convert.ToInt32(Console.ReadLine());

            Console.Write("1st Matrix col:");

            int b = Convert.ToInt32(Console.ReadLine());

            int [,] mtx1 = new int[a, b];

          for(int i=0; i<mtx1.GetLength(0); i++)
            {
                for (int j=0; j<mtx1.GetLength(1); j++)

                {
                    Console.Write($"Matrix index {i}{j} :");
                    mtx1[i, j] = Convert.ToInt32(Console.ReadLine());

                }
            }

            for (int i = 0; i < mtx1.GetLength(0); i++)
            {
                for (int j = 0; j < mtx1.GetLength(1); j++)

                {
                    Console.Write(mtx1[i,j] +"\t");

                }
                Console.WriteLine();
            }

            //2nd matrix 

            Console.Write("2nd Matrix Row:");

            int c = Convert.ToInt32(Console.ReadLine());

            Console.Write("2nd Matrix col:");

            int d = Convert.ToInt32(Console.ReadLine());

            int[,] mtx2 = new int[c, d];

           for(int i=0; i<mtx2.GetLength(0); i++)

            {
                for(int j=0; j<mtx2.GetLength(1); j++)

                {
                    Console.Write($"Matrix Index {i} {j} : ");
                    mtx2[i,j] = Convert.ToInt32(Console.ReadLine());
                }
            }

            for (int i = 0; i < mtx2.GetLength(0); i++)

            {
                for (int j = 0; j < mtx2.GetLength(1); j++)

                {
                    Console.Write(mtx2[i,j]+"\t");
                }
                Console.WriteLine();
            }
            Console.WriteLine();
            //matrix multipication 

            int[,] mtx3 = new int[a, d];

            if (b == c)
            {
                for (int i=0; i<mtx1.GetLength(0); i++)
                {
                    for (int j = 0; j < mtx2.GetLength(1); j++)
                    {
                        for (int k=0; k<mtx1.GetLength(1); k++)
                        {
                            mtx3[i, j] += mtx1[i, k] * mtx2[k, j];
                        }
                    }
                }

                for (int i = 0; i < mtx3.GetLength(0); i++)

                    {
                        for (int j = 0; j < mtx3.GetLength(1); j++)

                        {
                            Console.Write(mtx3[i, j] + "\t");
                        }
                        Console.WriteLine();
                    }
            }

            else
            {
                Console.WriteLine("Not Possible to Multipication");
            }



        }
    }
}
