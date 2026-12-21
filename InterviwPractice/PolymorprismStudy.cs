using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterviwPractice
{
    class PolymorprismStudy
    {
        public static void Main()
        {
            Child child = new Child();
            child.OverloadEx();
            Console.WriteLine(child.OverrideEx(1, 2));
           child.OverhideEx();
            Console.ReadLine();
        }
    }

    class Parent
    {
        public virtual int OverrideEx (int a, int b)
        {
            Console.Write("Parent Override Addition:");
            return a + b;
        }

        public void OverloadEx()
        {
            Console.WriteLine("Parent overload");
        }

        public void OverhideEx()
        {
            Console.WriteLine("Parent overhided");
        }
    }

    class Child : Parent
    {
        public override int OverrideEx(int a , int b)
        {
            Console.Write("Child Override Sub:");
            return a-b;
        }

        public void OverloadEx()
        {
            Console.WriteLine("Child overload");
        }

        public new void OverhideEx()
        {
            Console.WriteLine("Child overhided");
        }


    }
}
