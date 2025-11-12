using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Swich_Case
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int a = Convert.ToInt32(Console.ReadLine());

            switch(a)
            {
                case 0: Console.WriteLine("Zero");
                    break;
                case 1: Console.WriteLine("Positive");
                    break;
                default :
                    Console.WriteLine("Negative");
                    break;
            }
        }
    }
}
