using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Question_2
{

    class Choice
    {
        public static int SelectChoice()
        {
            Console.WriteLine("Enter your choice :");
            Console.WriteLine("1 :Additon");
            Console.WriteLine("2 :Subtraction");
            Console.WriteLine("3 :Multiplication");
            Console.WriteLine("4 :Division");
            Console.WriteLine("0 :Exit");

            String choice = Console.ReadLine();

            int num = int.Parse(choice);

            return num;
           

        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            int res;
            int num;
            Console.WriteLine("Enter number 1 :");
            String num1 = Console.ReadLine();
            int NUM1 = int.Parse(num1);

            Console.WriteLine("Enter number 2 :");
            String num2 = Console.ReadLine();
            int NUM2 = int.Parse(num2);

            while ((num = Choice.SelectChoice()) != 0  )
            {
                switch (num)
                {
                    case 1:
                        {
                            res = NUM1 + NUM2;
                            Console.WriteLine("Answer : " + res);
                            break;
                        }

                    case 2:
                        {
                            res = NUM1 - NUM2;
                            Console.WriteLine("Answer : " + res);
                            break;
                        }

                    case 3:
                        {
                            res = NUM1 * NUM2;
                            Console.WriteLine("Answer : " + res);
                            break;
                        }

                    case 4:
                        {
                            res = NUM1 / NUM2;
                            Console.WriteLine("Answer : " + res);
                            break;
                        }
                }
            }

        }
    }
}
