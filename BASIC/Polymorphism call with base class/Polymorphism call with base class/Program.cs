using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polymorphism_call_with_base_class
{
    class engine
    {
        public virtual void show()
        {
            Console.WriteLine("Engine has a sound");
        }
    }

    class bike:engine 
    {
        public override void show() { Console.WriteLine("Bike engine sound booooo"); }
    }

    class car:engine 
    {
        public override void show() { Console.WriteLine("car sound hummmmm"); }

    }

    
    internal class Program
    {
        static void Main(string[] args)
        {
            engine e1 = new bike();
            engine e2 = new car();

            e1.show();
            e2.show();
        }
    }
}
