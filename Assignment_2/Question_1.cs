using System.Numerics;

namespace Assignment_2
{

    class Person
    {
        protected string name { set; get; }
        protected int age { set; get; }

        public Person()
        {

        }
        public virtual void AcceptRecord()
        {
            Console.WriteLine("Enter name : ");
            this.name = Console.ReadLine();

            Console.WriteLine("Enter Age : ");

            this.age = int.Parse(Console.ReadLine());

        }

        public virtual void DisplayRecord()
        {
            Console.WriteLine("Name : "+this.name);
            Console.WriteLine("Age : " + this.age);
        }
    }

    class Employee : Person
    {
        protected int id { set; get; }
        protected double salary { set; get; }

        public Employee() { }
        public override void AcceptRecord()
        {
            base.AcceptRecord();
            Console.WriteLine("Enter ID : ");
            this.id = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter Salary : ");
            this.salary = double.Parse(Console.ReadLine());

        }

        public override void DisplayRecord()
        {
            base.DisplayRecord();

            Console.WriteLine("ID : " + this.id);
            Console.WriteLine("Salary : " + this.salary);
        }

        public virtual double CalcSalary()
        {
            return this.salary;
        }
    }

    class Labour : Employee
    {
        private int hours { set; get; }
        private double rate { set; get; }

        public Labour() { }
        public override void AcceptRecord()
        {
            base.AcceptRecord();
            Console.WriteLine("Enter hours : ");
            this.hours = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter rate : ");

            this.rate = double.Parse(Console.ReadLine());

        }

        public override void DisplayRecord()
        {
            base.DisplayRecord();
            Console.WriteLine("hours : " + this.hours);
            Console.WriteLine("rate : " + this.rate);
        }

        public sealed override double CalcSalary()
        {
            return this.hours * this.rate;
        }
    }
     
    class Manager : Employee
    {
        private int bonus { set; get; }
        

        public Manager() { }
        public override void AcceptRecord()
        {
            base.AcceptRecord();
            Console.WriteLine("Enter bonus : ");
            this.bonus = int.Parse(Console.ReadLine());

        }

        public override void DisplayRecord()
        {
            base.DisplayRecord();
            Console.WriteLine("Bonus : " + this.bonus);
        }

        public sealed override double CalcSalary()
        {
            return this.bonus + this.salary;
        }
    }

    class Salesman : Employee
    {
        private int comm { set; get; }


        public Salesman() { }
        public override void AcceptRecord()
        {
            base.AcceptRecord();
            Console.WriteLine("Enter Comm : ");
            this.comm = int.Parse(Console.ReadLine());

        }

        public override void DisplayRecord()
        {
            base.DisplayRecord();
            Console.WriteLine("Commission : " + this.comm);
        }

        public sealed override double CalcSalary()
        {
            return this.comm + this.salary;
        }
    }

    static class TotalSalary
    {
        public static double TotalSal(Employee[] emps)
        {

            double total = 0;
            foreach (Employee emp in emps)
            {
                total += emp.CalcSalary();
            }
            return total;
        }
    }
    

    internal class Question_1
    {
        static void Main(string[] args)
        {
            Salesman s1 = new Salesman();
            s1.AcceptRecord();
            s1.DisplayRecord();
            Console.WriteLine("Salary : " + s1.CalcSalary());


            Labour l1 = new Labour();
            l1.AcceptRecord();
            l1.DisplayRecord();
            Console.WriteLine("Salary : " + l1.CalcSalary());

            Salesman s2 = new Salesman();
            s2.AcceptRecord();
            s2.DisplayRecord();
            s2.CalcSalary();
            Console.WriteLine("Salary : " + s2.CalcSalary());


            Manager m2 = new Manager();
            m2.AcceptRecord();
            m2.DisplayRecord();
            Console.WriteLine("Salary : " + m2.CalcSalary());

            Employee[] emps = { s1, l1, s2, m2 };
            Console.WriteLine("Total Salary = " + TotalSalary.TotalSal(emps));

        }
    }
}
