using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    class Student
    {
        private string name { get; set; }
        private bool gender { get; set; }
        private int age { get; set; }
        private int std { get; set; }
        private char div { get; set; }
        private double marks { get; set; }

        public Student() { }

        public Student(string name,bool gender,int age,int std,char div,double marks)
        {
            this.name = name;
            this.gender = gender;
            this.age = age;
            this.std = std;
            this.div = div;
            this.marks = marks;           
        }

        public void AcceptRecord()
        {
            Console.WriteLine("Enter name :");
            this.name =  Console.ReadLine();

            Console.WriteLine("Enter gender :");
            this.gender = bool.Parse(Console.ReadLine());

            Console.WriteLine("Enter age :");
            this.age = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter std :");
            this.std = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter div :");
            this.div = char.Parse(Console.ReadLine());

            Console.WriteLine("Enter marks :");
            this.marks = double.Parse(Console.ReadLine());

        }

        public void Display()
        {          
                Console.WriteLine("----- Student Details -----");
                Console.WriteLine("Name   : " + this.name);
                Console.WriteLine("Gender : " + this.gender);
                Console.WriteLine("Age    : " + this.age);
                Console.WriteLine("Std    : " + this.std);
                Console.WriteLine("Div    : " + this.div);
                Console.WriteLine("Marks  : " + this.marks);           
        }

    }
    internal class Question_3
    {
        static void Main(string[] args)
        {
        
            Console.WriteLine("Enter Student Details :");
            Student s1 = new Student();
            s1.AcceptRecord();
            s1.Display();

        }
    }
}
