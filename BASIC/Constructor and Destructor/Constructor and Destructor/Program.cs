using System;

namespace Class_and_access_modifyre
{
    // Student class demonstrating encapsulation and access modifiers
    class Student
    {
        // Private fields (data hiding using encapsulation)
        private string name;
        private string id;
        private double cgpa;

        // Default constructor (no parameters)
        public Student()
        {
            Console.WriteLine("Default Constructor Called");
        }

        // Parameterized constructor (initializes object with given values)
        public Student(string name, string id, double cgpa)
        {
            this.name = name;
            this.id = id;
            this.cgpa = cgpa;
            Console.WriteLine("Parameterized Constructor Called");
        }

        // Destructor (called automatically by garbage collector when object is destroyed)
        ~Student()
        {
            Console.WriteLine("Destructor Called");
        }

        // Setter methods (to set or update private fields)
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

        // Getter methods (to access private fields from outside the class)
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

        // Method to display student information
        public void Show()
        {
            Console.WriteLine("\n--- Student Information ---");
            Console.WriteLine("Student Name: " + name);
            Console.WriteLine("Student ID: " + id);
            Console.WriteLine("Student CGPA: " + cgpa);
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            // Creating student object using parameterized constructor
            Student s1 = new Student("Bob", "B101", 3.50);

            // Creating student object using default constructor
            Student s2 = new Student();

            // Setting values for s1 using setter methods
            s2.SetName("Alice");
            s2.SetId("S456");
            s2.SetCgpa(3.95);



            // Displaying student information
            s1.Show();
            s2.Show();

        }
    }
}
