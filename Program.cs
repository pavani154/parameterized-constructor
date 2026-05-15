using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace parameterized_constructor
{
    class studnt
    {
        int sid;
        string name;
        int age;
        string feild;
        public studnt(int Sid,String Sname,int Age, string Feild)
        {
            sid = Sid;
            name = Sname;
            age = Age;
            feild = Feild;
        }
        public void displaystudent()
        {
            Console.WriteLine("student id is :" + sid);
            Console.WriteLine("student name is :" + name);
            Console.WriteLine("student age is:" + age);
            Console.WriteLine("student feild is:"+feild);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            studnt std = new studnt(101, "Abc", 23, "Elcetrical");
               std.displaystudent();
            studnt s = new studnt(102, "Xyz", 24, "Computers");
            s.displaystudent();
            studnt st = new studnt(103, "BGR", 25, "Elctronics");
            st.displaystudent();

        }
    }
}
