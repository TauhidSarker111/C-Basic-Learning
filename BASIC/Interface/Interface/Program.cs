using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interface
{
    interface animal
    {
        void MakeSound();
    }

    class cat : animal
    {
       public void MakeSound ()
        {
            Console.WriteLine("Mewo");
        }
    }

    class Dog : animal
    {
       public  void MakeSound()
        {
            Console.WriteLine("Ghew");
        }
    }


    internal class Program
    {
        static void Main(string[] args)
        {
            animal a = new cat();

            animal b = new Dog();

            a.MakeSound();
            b.MakeSound();


        }
    }
}
