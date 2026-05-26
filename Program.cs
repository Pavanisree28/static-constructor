using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace static_constructor
{
    class student
    {
        int id;
        string name;
        static string collegename = "AbcCollege";
        public student (int sid,string sname)
        {
            id= sid;
            name = sname;
        }
        static student ()
        {
            collegename = "JNTU-V";
        }
        public void Display()
        {
            Console.WriteLine("student name is :" + name);
            Console.WriteLine("stduent id is :" + id);

        }
        public static void  displaycollege()
        {
            Console.WriteLine("college name is :" + collegename);
        }
            

    }
    internal class Program
    {
        static void Main(string[] args)
        {
            student std = new student(1,"BCD");
            std.Display();
            student std1 = new student(2, "CDET");
            std1.Display(); 
            student std2 = new student(3, "FRTY");
            std2.Display();
            student.displaycollege();





        }
    }
}
