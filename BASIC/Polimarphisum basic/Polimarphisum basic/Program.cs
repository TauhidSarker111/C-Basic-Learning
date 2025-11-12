using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polimarphisum_basic
{
    class Student
    {
        private string Name { get; set; }
        private string Id { get; set; }

        public Student ()
            {
            Console.WriteLine("Defult constrator");
            }

        public Student ( string n, string i)
        {
            Name = n; Id = i;
        }

        public virtual void show ()
        {
            Console.WriteLine("Name :" + Name);
            Console.WriteLine("Id :" + Id);
        }
    }

    class C_student : Student
    {
        private int Semester {  get; set; }

        public C_student() 
        {
            Console.WriteLine("Defult constrator");
        }

        public C_student (string n,string i, int s):base (n,i)
        {
            Semester = s;
        }

        public override void  show()
        {
            base.show();
            Console.WriteLine("semester :"+Semester);
        }
    }


    class Ex_student:Student
    {
        private int Py { get; set; }

        public Ex_student ()
        {
            Console.WriteLine("Defult constrator");
        }

        public Ex_student (string n, string i,int p):base(n,i)
        {
            Py = p;

        }

        public override void show()
        {
            base.show();
            Console.WriteLine("Passing Year:"+Py);
        }

    }

    internal class Program
    {
        static void Main(string[] args)
        {
            C_student c1= new C_student("aa","11",3);
            Ex_student ex1= new Ex_student("bb","12",2023);

            c1.show();
            Console.WriteLine();
            ex1.show();
        }
    }
}
