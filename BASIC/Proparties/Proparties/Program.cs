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
        private string name; //
        public  string  Name  //properties (Properties name start with capital latter)
        {
            get { return name; }
            set { name = value; }
        }

        private string id;
        public string Id
        {
            get { return id;  }
            set { id = value; }
        }

        private int age;

        public int Age
        {
            get { return age; }
            set
            {
                if(value > 5) { age=value; }
                else { Console.WriteLine("Enter valid AGE"); }
            }
        }

        public Student ()
        {
            Console.WriteLine("Default Constrator called");
        }

        public Student (string n, string i,int a)
        {
            name = n;
            id = i;
            age = a;
            Console.WriteLine("Peramitarize Constrator called");
        }

        public void show ()
        {
            Console.WriteLine("Student Name:"+name);
            Console.WriteLine("Student id:" + id);
            Console.WriteLine("Student age:" + age);
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            //value set with propertis set get 
            Student s1 = new Student();
            s1.Name = "AA";
            s1.Id = "12";
            s1.Age = 2; // not set for conditon age must greater than 5

            Student s2 = new Student();
            s2.Name = "bb";
            s2.Id = "13";
            s2.Age = 9;

            //value set with peremitarize constrator
            Student s3 = new Student("cc","14",12);
            Student s4 = new Student("cc", "14", 3); //3 will register cause this is set by peramitarize constrator

            s1.show();
            Console.WriteLine();
            s2.show();
            Console.WriteLine();
            s3.show();
            Console.WriteLine();
            s4.show();
 


        }
    }
}
