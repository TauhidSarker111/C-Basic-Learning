using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task_3
{
    class Car
    {
        private string name;
        private string color;
        private int maxspeed;

        public Car ()
        {
            Console.WriteLine("Default constrator called");
        }

        //here we use this for diffranciate between current and old variable 
        public Car (string n, string c, int ms)
        {
            this.name = n;
            this.color = c;
            this.maxspeed = ms;

            Console.WriteLine("Peramitarize Constrtor Called");
        }

        public void setname(string n)
        {
            name = n;
        }
        public void setcolor(string c)
        {
            color = c;
        }
        public void setmaxspeed(int ms)
        {
            maxspeed = ms;
        }

        public string getname()
        {
            return name;
        }

        public string getcolor ()
        {
            return color;
        }

        public int getmaxspeed ()
        {
            return maxspeed;
        }

        ~Car ()
        {
            Console.WriteLine("Distracor called");
        }

        public void show ()
        {
            Console.WriteLine("car name :"+name);
            Console.WriteLine("car color :" + color);
            Console.WriteLine("car maxspeed :" + maxspeed);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Car c1 = new Car();

            c1.setname("bmw");
            c1.setcolor("Black");
            c1.setmaxspeed(120);

            Car c2 = new Car("byd", "Red", 130);

            c1.show();
            Console.WriteLine();
            c2.show();


        }
    }
}
