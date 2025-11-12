using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Method
{
    class Program
    {
        // This is a method with no return value and no parameters
        static void SayHello()
        {
            Console.WriteLine("Hello, welcome to C# method example!");
        }

        //without static method 
        void Hello()
        {
            Console.WriteLine("Hello, welcome to C# method example without static!");
        }

        // This method adds two numbers and returns the result
        static int AddNumbers(int a, int b)
        {
            int sum = a + b;
            return sum; // returns the result to where the method was called
        }

        static void Main(string[] args)
        {
            // Calling the method that just prints a message
            SayHello();

            //callin with out static 
            Program a1 = new Program() ;

            a1.Hello();

            // Calling the method with parameters and storing the result
            int result = AddNumbers(5, 3);

            Console.WriteLine("Sum of 5 and 3 is: " + result);
        }
    }
}
