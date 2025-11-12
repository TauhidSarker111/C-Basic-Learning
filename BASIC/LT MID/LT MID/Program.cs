using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace LT_MID
{
    class Libery
    {
        private string Title { get; set; }
        private string Author { get; set; }
        private int Yearpb { get; set; }

        public Libery()
        { }

        public Libery(string t, string a, int y)
        {
            Title = t; Author = a; Yearpb = y;
        }

        public virtual void DisplayInfo()
        {
            Console.WriteLine("BOOK TITLE :" + Title);
            Console.WriteLine("BOOK AUTHOR :" + Author);
            Console.WriteLine("BOOK PUBLISHED YEAR :" + Yearpb);
        }

        public virtual void CheckOutMessage()
        {
            
        }


    }

    class Books : Libery
    {
        private bool IsHardcover { get; set; }

        public Books() { }

        public Books(string t, string a, int y, bool i) : base(t, a, y)
        {
            IsHardcover = i;
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine("BOOK IS HARD COPY :" + IsHardcover);
        }

        public override void CheckOutMessage()
        {
            Console.WriteLine("Book Checked Out");
        }



    }

    class Tdvd : Libery
    {
        private int Dur { get; set; }

        public Tdvd() { }

        public Tdvd(string t, string a, int y, int d) : base(t, a, y)
        {
            Dur = d;
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine("BOOK DVD DURATION :" + Dur);

        }

        public override void CheckOutMessage()
        {
            Console.WriteLine("Tutorial DVD Checked Out");
        }


    }


    internal class Program
    {
        static void Main(string[] args)
        {
            Libery[] items = new Libery[100];
            int count = 0;
            

            while (true)
            {
                Console.WriteLine("ENTER BOOK DETAILS    ----->1");
                Console.WriteLine("ENTER ADD  DVD/BOOK   ----->2");
                Console.WriteLine("ENTER DELETE          ----->3");
                Console.WriteLine("ENTER EXIT            ----->0");
                Console.Write("ENTER OPTION:");
                int a = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine();

                if (a == 1)
                {
                    Console.WriteLine();
                    Console.WriteLine("--- Library Items ---");
                    Console.WriteLine();
                    for (int i = 0; i < count; i++)
                    {
                        Console.WriteLine("Item" + (i + 1) + ":");
                        items[i].CheckOutMessage();
                        items[i].DisplayInfo();
                        Console.WriteLine();


                    }
                }


                else if (a == 2)

                {
                    Console.Write("Enter Title: ");
                    string title = Console.ReadLine();
                    Console.Write("Enter Author: ");
                    string author = Console.ReadLine();
                    Console.Write("Enter Published Year: ");
                    int year = Convert.ToInt32(Console.ReadLine());


                    Console.Write("Enter item type (book(1)/dvd(2)): ");
                    int itemType = Convert.ToInt32(Console.ReadLine());

                    if (itemType == 1)
                    {

                        Console.Write("Is Hardcover (true/false): ");
                        bool isHard = Convert.ToBoolean(Console.ReadLine());
                        items[count++] = new Books(title, author, year, isHard);
                        Console.WriteLine();
                        Console.WriteLine("Book added successfully!");
                        Console.WriteLine();

                    }
                    else if (itemType == 2)
                    {

                        Console.Write("Enter Duration in minutes: ");
                        int duration = Convert.ToInt32(Console.ReadLine());
                        items[count++] = new Tdvd(title, author, year, duration);
                        Console.WriteLine();
                        Console.WriteLine("Tutorial DVD added successfully!");
                        Console.WriteLine();

                    }
                }


                else if (a == 3)

                {
                    Console.Write("Enter index of item to delete: ");
                    int ix = Convert.ToInt32(Console.ReadLine());
                    int index = ix - 1;

                    if (index >= 0 && index < count)
                    {

                        for (int i = index; i < count - 1; i++)
                        {
                            items[i] = items[i + 1];
                        }

                        count--;

                        Console.WriteLine("Item removed successfully.");
                        Console.WriteLine();
                    }
                }

                else if (a == 0)

                {
                    Console.WriteLine("Program Exited");
                    break;
                }

                else
                {
                    Console.WriteLine("Invalid Input");
                }

            }
            }
        }
    }
