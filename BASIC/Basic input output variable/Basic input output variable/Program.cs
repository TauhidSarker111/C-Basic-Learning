using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Basic_input_output_variable
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //basic code of c# 

            /* code 
             * writing 
             */
            Console.WriteLine("My name is tauhid ");

            //Data type
            string a1 = "hi";
            float a2 = 33.3F;
            double a3 = 44.55;
            int a4 = 6;
            char a5 = 't';
            bool a6 = true;

            //sum 

            int a = 4;
            double b = 6.7;
            double c=a+b;

            Console.WriteLine("Sum Result is :" + c);

            //castom input sum



            int d;
            int e;
            Console.Write("enter 1st number:");
                
            d = Convert.ToInt32(Console.ReadLine());

            Console.Write("enter 2nd number:");
            e = Convert.ToInt32(Console.ReadLine());

            int f = d + e;
            Console.WriteLine("Sum result is : " + f);




        }
    }
}
