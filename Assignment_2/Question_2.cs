namespace Assignment_2_Q2
{
    internal class Program
    {

        struct Student
        {
            // private data members (default access specifier)
            private string name;
            private bool gender;
            private int age;
            private int std;
            private char div;
            private double marks;

            // ❌ Default constructor NOT allowed in struct
            // public Student() { }  // INVALID

            // ✔ Parameterized constructor
            public Student(string name, bool gender, int age, int std, char div, double marks)
            {
                this.name = name;
                this.gender = gender;
                this.age = age;
                this.std = std;
                this.div = div;
                this.marks = marks;
            }

            // Get and Set methods
            public void SetName(string name) { this.name = name; }
            public string GetName() { return this.name; }

            public void SetGender(bool gender) { this.gender = gender; }
            public bool GetGender() { return this.gender; }

            public void SetAge(int age) { this.age = age; }
            public int GetAge() { return this.age; }

            public void SetStd(int std) { this.std = std; }
            public int GetStd() { return this.std; }

            public void SetDiv(char div) { this.div = div; }
            public char GetDiv() { return this.div; }

            public void SetMarks(double marks) { this.marks = marks; }
            public double GetMarks() { return this.marks; }

            // AcceptDetails() method
            public void AcceptDetails()
            {
                Console.Write("Enter Name   : ");
                name = Console.ReadLine();

                Console.Write("Enter Gender (true/false): ");
                gender = bool.Parse(Console.ReadLine());

                Console.Write("Enter Age    : ");
                age = int.Parse(Console.ReadLine());

                Console.Write("Enter Std    : ");
                std = int.Parse(Console.ReadLine());

                Console.Write("Enter Div    : ");
                div = char.Parse(Console.ReadLine());

                Console.Write("Enter Marks  : ");
                marks = double.Parse(Console.ReadLine());
            }

            // PrintDetails() method
            public void PrintDetails()
            {
                Console.WriteLine("\n--- Student Details ---");
                Console.WriteLine("Name   : " + name);
                Console.WriteLine("Gender : " + gender);
                Console.WriteLine("Age    : " + age);
                Console.WriteLine("Std    : " + std);
                Console.WriteLine("Div    : " + div);
                Console.WriteLine("Marks  : " + marks);
            }
        }
        static void Main(string[] args)
        {
            Student s1 = new Student();
            s1.AcceptDetails();
            s1.PrintDetails();

            // Using parameterized constructor
            Student s2 = new Student("Amit", true, 20, 12, 'A', 88.5);
            s2.PrintDetails();
        }
    }
}
