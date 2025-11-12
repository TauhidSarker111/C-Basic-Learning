using System;

namespace Class_and_access_modifyre
{
    class Student
    {
        // Private variables
        private string name;
        private string id;
        private double cgpa;

        // Default constructor
        public Student()
        {
            Console.WriteLine("Default Constructor Called");
        }

        // Parameterized constructor
        public Student(string n, string i, double cg)
        {
            name = n;
            id = i;
            cgpa = cg;
        }

        // Set methods
        public void SetName(string n)
        {
            name = n;
        }

        public void SetId(string i)
        {
            id = i;
        }

        public void SetCgpa(double cg)
        {
            cgpa = cg;
        }

        // Get methods
        public string GetName()
        {
            return name;
        }

        public string GetId()
        {
            return id;
        }

        public double GetCgpa()
        {
            return cgpa;
        }

        public void Show()
        {
            Console.WriteLine("Student Name: " + name);
            Console.WriteLine("Student Id: " + id);
            Console.WriteLine("Student CGPA: " + cgpa);
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Student s1 = new Student("John", "S123", 3.85);
            s1.Show();

            // Using set methods to change values
            s1.SetName("Alice");
            s1.SetId("S456");
            s1.SetCgpa(3.95);

            Console.WriteLine("\nAfter modifying values using setters:");
            Console.WriteLine("Name: " + s1.GetName());
            Console.WriteLine("ID: " + s1.GetId());
            Console.WriteLine("CGPA: " + s1.GetCgpa());
        }
    }
}
