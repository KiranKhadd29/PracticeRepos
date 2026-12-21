using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterviwPractice
{
    class AbstactAndInterface : AbstactDemo, IDemo, IDemo2
    {
        public override int Addition(int a, int b)
        {
            return a + b;
        }

        public int Substarction(int a, int b)
        {
            return a-b;
        }
        public int Mul(int a, int b)
        {
            return a * b;
        }

        public void Display()
        {
            Console.Write("Interface func ");
        }
        public static void Main()
        {
            AbstactAndInterface ai = new AbstactAndInterface();
            ai.Display();
            int a = ai.Addition(1, 2);
            int b = ai.Substarction(2, 2);
            int c = ai.Mul(2, 9);

            Console.WriteLine(
                $"Addition = {a}\n"
                + $"Substarction = {b}\n"
                + $"Multiplication = {c}\n"
                );
            Console.ReadLine();
        }
    }

    abstract class AbstactDemo
    {
        public abstract int Addition(int a, int b);
    }

    interface IDemo
    {
        int Substarction(int a, int b);
        int Mul(int a, int b);

        void Display();
    }

    interface IDemo2
    {
        int Substarction(int a, int b);
        int Mul(int a, int b);

        void Display();
    }


}
