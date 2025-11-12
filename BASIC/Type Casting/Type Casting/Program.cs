using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Type_Casting
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //char(2bit) to int(4bit) to long(4bit) to float(4bit) to double (8bit) 
            //we dont go reverse normallyin type cast----- if we go reverse we need follow 2nd method

            // Implicit Casting: int to double (done automatically)
            int a = 10;
            double b = a;
            Console.WriteLine("Implicit: int to double = " + b);

            // Explicit Casting: double to int (manual cast)
            double x = 9.8;
            int y = (int)x;
            Console.WriteLine("Explicit: double to int = " + y);

            // String to int using Convert
            Console.Write("Enter a number: ");
            string input = Console.ReadLine();
            int z = Convert.ToInt32(input);
            Console.WriteLine("String to int = " + z);
            //or 
            Console.Write("Enter a number: ");
            int z1 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("String to int = " + z1);
        }
    }
}
