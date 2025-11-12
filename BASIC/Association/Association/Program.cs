using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Association
{
    class Student
    {
      public string Name { get; set; }

    }

    class Teacher
    {
        public string Name { get; set; }

        public List<Student> s1 = new List<Student>();
    }


    internal class Program
    {
        static void Main(string[] args)
        {
            Teacher t = new Teacher { Name= "Tasa" };

            t.s1.Add(new Student { Name = "ABC" });
            t.s1.Add(new Student { Name = "A22" });

            Console.WriteLine("Teacher Name:"+t.Name);

            foreach(var i in t.s1) { Console.WriteLine(i.Name); }

            Teacher t2 = new Teacher { Name = "Sarker" };

            t2.s1.Add(new Student { Name = "Art4343" });
            t2.s1.Add(new Student { Name = "4rtt2" });


            Console.WriteLine("Teacher Name:" + t2.Name);

            foreach (var i in t2.s1) { Console.WriteLine(i.Name); }
        }
    }
}
