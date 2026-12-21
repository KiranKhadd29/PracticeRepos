using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterviwPractice
{
    public delegate string Test();
    public delegate void Addition(int a, int b);
    class DelegateStudy
    {
        public string Test()
        {
            return "Hello";
        }

        public void Addition(int a, int b)
        {
            Console.WriteLine("Addition :" + (a + b));
        }
        
        public static void Main()
        {
            DelegateStudy del = new DelegateStudy();
            Test testObj = new Test(del.Test);
            testObj();

            Addition add = new Addition(del.Addition);
            add(1, 2);

            Console.ReadLine();
        }
    }
}
