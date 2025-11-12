using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Xml.Linq;

namespace Abstraction
{
    abstract class empyee
    {
        private string Name { get; set; }
        private string Id { get; set; }

        public abstract double CalculateSalary();

        public empyee(string Name,string Id )
        { 
            this.Name = Name;
            this.Id = Id;
        }

        public virtual void ShowDetails()
        {
            Console.WriteLine("Name:" + Name);
            Console.WriteLine("Id:"+Id);
        }

    }

    class Teacher : empyee
    {
       private int NumberofCourses { get; set; }
       private int BaseSalary { get; set; }

        public Teacher (string Name,string Id,int BaseSalary,int NumberofCourses) : base(Name,Id)
        {
            this.NumberofCourses = NumberofCourses;
            this.BaseSalary = BaseSalary;
        }

        public override double CalculateSalary()
        {
            return (BaseSalary + (NumberofCourses * 500));
        }

        public override void ShowDetails()
        {
            base.ShowDetails();
            Console.WriteLine("Salary:"+ this.CalculateSalary());
        }

    }

    class Adm : empyee
    {
        private int BaseSalary1 { get; set; }
        private int YearsOfExperience { get; set; }

        public Adm(string Name, string Id, int BaseSalary1, int YearsOfExperience) : base(Name, Id)
        {
            this.BaseSalary1 = BaseSalary1;
            this.YearsOfExperience = YearsOfExperience;
        }

        public override double CalculateSalary()
        {
            return (BaseSalary1 + (YearsOfExperience * 1000));
        }

        public override void ShowDetails()
        {
            base.ShowDetails();
            Console.WriteLine("Salary:" + this.CalculateSalary());
        }
    }



    internal class Program
    {
        static void Main(string[] args)
        {

            empyee e1 = new Teacher("Tasa", "123", 400, 5);
            empyee e2 = new Adm("Abc", "889", 400, 3);

            e1.ShowDetails();
            e2.ShowDetails();

        }
    }
}
