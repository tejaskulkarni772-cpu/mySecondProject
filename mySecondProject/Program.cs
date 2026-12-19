using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mySecondProject
{
    internal class Program
    {
        void oddEven()
        {
            int a = 12;
            if (a % 2 == 0)
            {
                Console.WriteLine($"{a} is an even");
            }
            else
            {
                Console.WriteLine($"{a} is an odd");
            }
        }

        void FindGreatest()
        {
            int a = 40, b = 50, c = 56;
            if (a > b && a > c)
            {
                Console.WriteLine($"{a} is greatest");
            }
            else if (b > a && b > c)
            {
                Console.WriteLine($"{b} is greatest");

            }
            else if (a == b && b == c && c == a)
            {
                Console.WriteLine($"All are equal");

            }
            else
            {
                Console.WriteLine($"{c} is greatest");

            }
        }

        void switchOperations()
        {
            int a, b, c, ch;
            Console.WriteLine("Enter first number");
            a = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter second number");
            b = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter your choice\n 1.Addition\n 2.Substraction\n 3.Multiplication\n 4.Division");
            ch = Convert.ToInt32(Console.ReadLine());

            switch (ch)
            {
                case 1:
                    {
                        c = a + b;
                        Console.WriteLine($"Addition={c}");
                        break;
                    }
                case 2:
                    {
                        c = a - b;
                        Console.WriteLine($"Substraction={c}");
                        break;
                    }
                case 3:
                    {
                        c = a * b;
                        Console.WriteLine($"Multiplication={c}");
                        break;
                    }
                case 4:
                    {
                        c = a / b;
                        Console.WriteLine($"Division={c}");
                        break;
                    }
                default:
                    {
                        Console.WriteLine("Please enter the correct choice");
                        break;
                    }
            }
        }

        void Add()
        {
            Console.WriteLine("Welcome");
            Add();
        }
        void recursiveDisplay(int i)
        {
            Console.WriteLine("Welcome=>" + i);
            i++;
            if (i <= 10)
            {
                recursiveDisplay(i);

            }
            else
            {
                Console.WriteLine("Stopped");
            }
        }

        void recursiveSwtich()
        {
            int a, b, c, ch, i;
            Console.WriteLine("Enter first number");
            a = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter second number");
            b = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter your choice\n 1.Addition\n 2.Substraction\n 3.Multiplication\n 4.Division");
            ch = Convert.ToInt32(Console.ReadLine());

            switch (ch)
            {
                case 1:
                    {
                        c = a + b;
                        Console.WriteLine($"Addition={c}");
                        break;
                    }
                case 2:
                    {
                        c = a - b;
                        Console.WriteLine($"Substraction={c}");
                        break;
                    }
                case 3:
                    {
                        c = a * b;
                        Console.WriteLine($"Multiplication={c}");
                        break;
                    }
                case 4:
                    {
                        c = a / b;
                        Console.WriteLine($"Division={c}");
                        break;
                    }
                default:
                    {
                        Console.WriteLine("Please enter the correct choice");
                        break;
                    }
            }
            Console.WriteLine("Do you want to continue?Yes(1)/No(0)");
            i = Convert.ToInt32(Console.ReadLine());
            if (i == 1)
            {
                recursiveSwtich();
            }
            else
            {
                Console.WriteLine("Stopped");
            }
        }
        void calculatePercentage()
        {
            int m1, m2, m3, total;
            double per;
            string result, grade;

            Console.Write("Enter marks of Subject 1: ");
            m1 = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter marks of Subject 2: ");
            m2 = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter marks of Subject 3: ");
            m3 = Convert.ToInt32(Console.ReadLine());

            total = m1 + m2 + m3;
            per = (total / 300.0) * 100;

            if (per < 40)
            {
                result = "Fail";
            }
            else
            {
                result = "Pass";
            }

            if (per < 40)
            {
                grade = "Poor";
            }
            else if (per >= 40 && per <= 59)
            {
                grade = "Average";
            }
            else if (per >= 60 && per <= 79)
            {
                grade = "Good";
            }
            else if (per >= 80 && per <= 100)
            {
                grade = "Excellent";
            }
            else
            {
                grade = "Invalid Grade";
            }

            Console.WriteLine("\nTotal Marks = " + total);
            Console.WriteLine("Percentage = " + per + "%");
            Console.WriteLine("Result = " + result);
            Console.WriteLine("Grade = " + grade);

            Console.ReadLine();
        }
        void findTriangle()
        {
            int a, b, c;

            Console.Write("Enter 1st side: ");
            a = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter 2nd side: ");
            b = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter 3rd side: ");
            c = Convert.ToInt32(Console.ReadLine());

            if (a == b && b == c)
            {
                Console.WriteLine("Equilateral Triangle");//Equilateral: All three sides are equal.

            }
            else if (a == b || b == c || a == c)
            {
                Console.WriteLine("Isosceles Triangle");//Isosceles: Any two sides are equal.
            }
            else
            {
                Console.WriteLine("Scalene Triangle");//Scalene: All three sides are different.
            }

            Console.ReadLine();
        }

        void factorial()
        {
            Console.Write("Enter a number: ");
            int n = Convert.ToInt32(Console.ReadLine());

            long fact = 1;

            for (int i = 1; i <= n; i++)
            {
                fact = fact * i;
            }

            Console.WriteLine("Factorial = " + fact);
        }

        void checkPrime()
        {
            Console.Write("Enter a number: ");
            int n = Convert.ToInt32(Console.ReadLine());

            int count = 0;

            for (int i = 1; i <= n; i++)
            {
                if (n % i == 0)
                {
                    count++;
                }
            }

            if (count == 2)
            {
                Console.WriteLine("Prime Number");
            }
            else
            {
                Console.WriteLine("Not a Prime Number");
            }
        }
        //without third vatiable fibonacci series

        void checkFibonacciwithoutthird()
        {
            int a = 0, b = 1, n;

            Console.Write("Enter number of terms: ");
            n = Convert.ToInt32(Console.ReadLine());

            for (int i = 1; i <= n; i++)
            {
                Console.Write(a + " ");

                a = a + b;
                b = a - b;
            }
        }
        //with third vatiable fibonacci series
        void withthirdFibonacci()
        {
            int a = 0, b = 1, c, n;

            Console.Write("Enter number of terms: ");
            n = Convert.ToInt32(Console.ReadLine());

            for (int i = 1; i <= n; i++)
            {
                Console.Write(a + " ");

                c = a + b;
                a = b;
                b = c;
            }
        }

        void printPattern()
        {
            for (int i = 1; i <= 19; i += 2)
            {
                Console.Write(i + "/" + (i + 1));

                if (i < 19)
                {
                    Console.Write(" + ");
                }
            }
        }
            static void Main(string[] args)
        {
            Program p = new Program();
            //p.oddEven();
            //p.FindGreatest();
            //p.recursiveDisplay(1);
            //p.switchOperations();
            //p.recursiveSwtich();
            //p.calculatePercentage();
            //p.findTriangle();
            //p.factorial()
            //p.checkPrime();
            //p.checkFibonacciwithoutthird();
            //p.withthirdFibonacci();
            p.printPattern();
        }
    }
}
