using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4
{
    using System;

    namespace ConsoleApp4
    {
        internal class Program
        {
            static void Main(string[] args)
            {
                Program obj = new Program();

                obj.printGreet("Jerome", "Austria");
                obj.printGreet("Jerome Austria");

                obj.computeTotal(10.0, 50.0);
                obj.computeTotal(10.0, 50.0, 5.25);

                Console.WriteLine("\nPress any key to exit...");
                Console.ReadKey();
            }

            public void printGreet(string fname, string lname)
            {
                Console.WriteLine("Hello " + fname + " " + lname);
            }

            public void printGreet(string fullName)
            {
                Console.WriteLine("Welcome, " + fullName);
            }

            public void computeTotal(double totalItem, double price)
            {
                double total = totalItem * price;
                Console.WriteLine("Total Price: " + total);
            }

            public void computeTotal(double totalItem, double price, double shipping)
            {
                double total = (totalItem * price) + shipping;
                Console.WriteLine("Total Price with shipping: " + total);
            }
        }
    }
}
    