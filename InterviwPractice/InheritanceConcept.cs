using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterviwPractice
{
    class InheritanceConcept
    {
        public static void Main()
        {
            ChildClass child = new ChildClass();
            int add = child.Add(1, 2);
            int sub = child.Sub(2, 2);
            int mul = child.Mul(2, 2);

            ChildClass child2 = new ChildClass("Hello");

            ChildClass child3 = new ChildClass(child2);

            Console.WriteLine($"Addition = {add}\n Substraction = {sub}\n Multiplication = {mul}");
            Console.ReadLine();
        }
    }

    class ParentClass
    {
        public int Add (int a, int b)
        {
            return a + b;
        }
        public int Sub(int a, int b)
        {
            return a - b;
        }
    }

    class ChildClass : ParentClass
    {
        //constructor
        public ChildClass()
        {
            Console.WriteLine("Child Class Constructor");
        }

        public ChildClass(string hello)
        {
            Console.WriteLine($"Child Class  PARA Constructor. And its para {hello}");
        }

        public ChildClass(ChildClass c)
        {
            Console.WriteLine($"Child Class COPY Constructor and its obj is {c}");
        }
        public int Mul (int a, int b)
        {
            return a * b;
        }
    }
}
