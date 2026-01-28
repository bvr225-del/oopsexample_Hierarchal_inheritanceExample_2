using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oopsexample_Hierarchal_inheritanceExample_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            FirstChild first = new FirstChild();
            // Displaying Child Name and Father Name for
            // ChildFirst
            string FirstChildName = first.FirstChildDName();
            string FatherName = first.FatherName();
            Console.WriteLine("===========================================");
            Console.WriteLine("My name is " + first.FirstChildDName() + " My father name is " + first.FatherName());
            SecondChild second = new SecondChild();
            // Displaying Child Name and Father Name for
            // ChildSecond
            Console.WriteLine("My name is " + second.SecondChildDName() + " My father name is " + second.FatherName() + ".");
            Console.WriteLine("===========================================");
            Console.ReadLine();
        }
    }
}
/*output:
 ==============================================
My name is Sunil My father name is Anil
My name is Nikhil My father name is Anil.
==============================================



*/