using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Gedgets_invertory
{
    class Gadget
    {
        private string name;
        private string brand;
        private int reyear;
        private string ctg;

        public string Name
        {
            get; set;
        }

        public string Brand
        {
            get; set;
        }

        public int Reyear
        {
            get; set;
        }

        public string Ctg
        {
            get; set;
        }


        public Gadget (string n,string b,int y,string c)
        {
             name = n;
             brand = b;
             reyear = y;
             ctg = c;

        }

        public void disply ()
        {
            Console.WriteLine("GADGET NAME : " + name);
            Console.WriteLine("GADGET BRAND : " + brand);
            Console.WriteLine("GADGET RELEASE YEAR : " + reyear);
            Console.WriteLine("GADGET CATAGORY : " + ctg);
        }


    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Gadget[] g = new Gadget[100];

            int index = 0;
            Console.WriteLine("                                                        NAME:TAUHID SARKER");
            Console.WriteLine("                                                         SERIAL NUMBER:13");
            Console.WriteLine("                                                          ID:23-52773-2");
            Console.WriteLine("                       -----------------------------------------------------------------------------");
            Console.WriteLine();
            Console.WriteLine();

            while (true)
            {
                Console.WriteLine("<<<---------GADGETS INVENTORY-------->>>");
                Console.WriteLine("   SHOW ALL GADGET DETAILS  ------>1");
                Console.WriteLine("   ADD GADGET               ------>2");
                Console.WriteLine("   DELETE GADGET            ------>3");
                Console.WriteLine("   EXIT                     ------>0");
                Console.Write("ENTER YOUR CHOISE:");
                int c = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine();
              

                if (c == 0) 
                {
                    Console.WriteLine("-----PROGRAM EXITED------");
                    break;
                }

                else {

                    switch (c)
                    {

                        case 1:

                            if (index == 0)
                            {
                                Console.WriteLine("____EMPTY INVENTORY____");
                                Console.WriteLine();
                            }

                            else
                            {

                                for (int i = 0; i < index; i++)
                                {
                                    Console.WriteLine("SERIAL NO:" + (i + 1));
                                    g[i].disply();
                                    Console.WriteLine();
                                }
                            }

                            break;

                        case 2:

                            if (index < 100)

                            { 
                            Console.Write("ENTER GADGET NAME:");
                            string n = Console.ReadLine();
                            Console.Write("ENTER GADGET BRAND:");
                            string b = Console.ReadLine();
                            Console.Write("ENTER GADGET RELEASE YEAR:");
                            int y = Convert.ToInt32(Console.ReadLine());

                            Console.Write("ENTER GADGET CATAGORY(Smartphone(1), Laptop(2), Smartwatch(3), Tablet(4) ):");
                            string ca = Console.ReadLine();

                            if (ca == "1") { ca = "Smartphone"; }
                            else if (ca == "2") { ca = "Laptop"; }
                            else if (ca == "3") { ca = "Smartphone"; }
                            else if (ca == "4") { ca = "Tablet"; }

                            g[index++] = new Gadget(n, b, y, ca);

                            Console.WriteLine("-----GADGET ADDED SUCCESSFULLY-----");
                            Console.WriteLine();

                            }

                            else
                            {
                                Console.WriteLine("_______INVERTORY FULL______");
                                Console.WriteLine();
                            }

                            break;

                        case 3:

                            if (index == 0)
                            {
                                Console.WriteLine("____NO GADGET TO DELETE____");
                                Console.WriteLine();
                            }

                            else {

                            Console.Write("ENTER SERIAL FOR DELETE:");
                            int na = Convert.ToInt32(Console.ReadLine());
                            Console.WriteLine();
                            Console.WriteLine("___DELETE GADGET DETAILS___");
                            g[na-1].disply();

                            for( int i = na; i<index; i++)
                            {
                                g[i - 1] = g[i];
                            }
                            Console.WriteLine("-----GADGET DELETE SUCCESSFULLY-----");
                            Console.WriteLine();
                            index--;

                            }

                            break;

                         default: 
                            Console.WriteLine("ENTER VALID INPUT");
                            Console.WriteLine();
                            break;
                    }
                }



            }
           
        }
    }
}
