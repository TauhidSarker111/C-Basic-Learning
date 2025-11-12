using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// Class = Reference Type
class Person
{
    public string Name;
    public int Age;

    public void Display()
    {
        Console.WriteLine("Class Object:");
        Console.WriteLine("Name: " + Name + ", Age: " + Age);
    }
}

// Struct = Value Type
struct Point
{
    public int X;
    public int Y;

    public void Show()
    {
        Console.WriteLine("Struct Object:");
        Console.WriteLine("X = " + X + ", Y = " + Y);
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Using class (stored on heap)
        Person p1 = new Person();
        p1.Name = "Tauhid";
        p1.Age = 24;
        p1.Display();

        // Using struct (stored on stack)
        Point pt1 = new Point();
        pt1.X = 100;
        pt1.Y = 200;
        pt1.Show();

        // Showing value-type behavior
        Point pt2 = pt1; // creates a copy
        pt2.X = 500;

        Console.WriteLine("\nAfter changing pt2.X to 500:");
        Console.WriteLine("pt1.X = " + pt1.X); // unchanged
        Console.WriteLine("pt2.X = " + pt2.X); // changed

        // Showing reference-type behavior
        Person p2 = p1; // reference copy
        p2.Name = "Changed Name";

        Console.WriteLine("\nAfter changing p2.Name:");
        Console.WriteLine("p1.Name = " + p1.Name); // changed
        Console.WriteLine("p2.Name = " + p2.Name); // changed
    }
}

