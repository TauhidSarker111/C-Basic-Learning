using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Structure_and_array_of_object
{
    struct student
    {
        public string name;
        public string id;
        public double cgpa;
    };

    internal class Program
    {
        static void Main(string[] args)
        {
            student[] s = new student[100];

            int index = 0;



            while (true)
            {

                Console.WriteLine("-----Student Option-----");
                Console.WriteLine("STUDENT DETAILS ----->1");
                Console.WriteLine("STUDENT ADD     ----->2");
                Console.WriteLine("STUDENT DELETE  ----->3");
                Console.WriteLine("EXIT            ----->0");
                Console.WriteLine();
                Console.Write("   Enter Your Choice: ");
                int a = Convert.ToChar(Console.ReadLine());
                Console.WriteLine();

                if (a == '0')
                {
                    Console.WriteLine("Program EXITED");
                    break;
                }

                else if (a == '1')
                {
                    if (index == 0)
                    {
                        Console.WriteLine("No Details to Show");
                        Console.WriteLine();
                    }


                        for (int i = 0; i < index; i++)
                        {   
                            Console.WriteLine("Sl No: " + (i+1));
                            Console.WriteLine("Student Name: " + s[i].name);
                            Console.WriteLine("Student Id: " + s[i].id);
                            Console.WriteLine("Student Cgpa: " + s[i].cgpa);
                            
                            Console.WriteLine();
                        }
                }

                    else if (a == '2')
                    {
                        Console.Write("Enter Hpw Many Student You Wanted To add: ");
                        int n = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine();

                    for (int i = index; i < index + n; i++)

                        {
                            Console.Write("Eneter Student Name: ");
                            s[i].name = Console.ReadLine();
                            Console.Write("Eneter Student id: ");
                            s[i].id = Console.ReadLine();
                            Console.Write("Eneter Student cgpa: ");
                            s[i].cgpa = Convert.ToInt32(Console.ReadLine());
                            Console.WriteLine("   Student Added Successfully");
                            Console.WriteLine();
                        }


                        index += n;

                    }

                    else if (a == '3')
                    {
                        Console.Write("Enter Your Sl No:");
                        int n = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine();

                    Console.WriteLine("name-->" + s[n].name + "id-->" + s[n].id + "cgpa--->" + s[n].cgpa);
                    Console.WriteLine();

                    if (index == 0)
                    {
                        Console.WriteLine("No Details to Delete");
                    }


                            for (int i = n - 1; i < index; i++)
                            {
                                s[i] = s[i + 1];
                            }

                            index--;

                     Console.WriteLine("Delete Successfully");
                    Console.WriteLine();

                }

                        else
                        {
                            Console.WriteLine("Invalid Input");
                        }




             }

            }
        }
    }
    
   
