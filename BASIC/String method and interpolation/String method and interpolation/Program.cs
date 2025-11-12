using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace String_method_and_interpolation
{
    internal class Program
    {
        static void Main(string[] args)
        {

            string name = "Tauhid";
            string message = "ll Hello, welcome to C#! ll";

            // String Interpolation using '$' sign we print multiple value without '+' sign 
            Console.WriteLine($"Hi {name} and message is {message}");

            // String Methods
            Console.WriteLine("Upper: " + name.ToUpper());         // TAUHID
            Console.WriteLine("Lower: " + name.ToLower());         // tauhid
            Console.WriteLine("Length: " + name.Length);           // 6
            Console.WriteLine("Trimmed: '" + message.Trim('l') );// removes 'l'
            Console.WriteLine("Contains 'C#': " + message.Contains("C#")); // true
            Console.WriteLine("Replace: " + message.Replace("C#", "CSharp")); // replaces text

        }
    }
}
