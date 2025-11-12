using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Class_and_access_modifyre
{
    class Student
    {
        public string name;
        public string id;
        public double cgpa;

        //defult constructor 
        public Student()
        {
            Console.WriteLine("Defult Constructor Called");
        }

        //Peramitaraize Constrotor called 
        public Student(string n, string i, double cg)
        {
            name = n;
            id = i;
            cgpa = cg;
        }

        public void show()
        {
            Console.WriteLine("Student Name: " + name);
            Console.WriteLine("Student Id: " + id);
            Console.WriteLine("Student Cgpa: " + cgpa);

        }


    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Student s1 = new Student("aa", "vv", 3.44);
            s1.show();

        }
    }
}
