using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterviwPractice
{
    class Program
    {
        public int Add(int a, int b)
        {
            return a + b;
        }
        public static int Sub(int a, int b)
        {
            return a - b;
        }
        static void Main(string[] args)
        {
            //for non static fun
            Program p = new Program();
            int test = p.Add(1, 2);

            //for static fun
            int test2 = Sub(3, 2);

            Console.ReadLine();
        }
    }
}
