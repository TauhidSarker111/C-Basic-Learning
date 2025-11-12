using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Proparties
{
    class Student
    {
        private string Name  //properties (Properties name start with capital latter)
        {
            get; set;
        }
        private string Id
        {
            get; set; 
        }
        private int Age
        {
            get; set;

        }

        public Student()
        {
            Console.WriteLine("Default Constrator called");
        }

        public Student(string n, string i, int a)
        {
            Name = n;
            Id = i;
            Age = a;
            Console.WriteLine("Peramitarize Constrator called");
        }

        public void show()
        {
            Console.WriteLine("Student Name:" + Name);
            Console.WriteLine("Student id:" + Id);
            Console.WriteLine("Student age:" + Age);
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {

            //value set with peremitarize constrator
            Student s3 = new Student("cc", "14", 12);

            s3.show();


        }
    }
}
