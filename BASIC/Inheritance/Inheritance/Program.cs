using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Xml.Linq;

namespace Inheritance
{
    class Person
    {
        private string Name { get; set; }
        private string Id { get; set; }

        public Person()
        {
            Console.WriteLine("Defualt Constror");
        }

        public Person(string n, string i)
        {
            Name = n;
            Id = i;
        }

        public void show()
        {
            Console.WriteLine("Name :" + Name);
            Console.WriteLine("Id :"+Id);
        }

    }

    class Student : Person
    {
        protected int cgpa { get; set; }

        public Student()
        {
            Console.WriteLine("Defualt Constror");
        }

        public Student(string n, string i, int cg):base(n, i) 
        {
            cgpa = cg;
        }

        public void show()
        {
            base.show();
            Console.WriteLine("Cgpa: "+cgpa);
        }

    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Student s1 = new Student("AA", "122", 4);
            s1.show();
        }
    }
}
