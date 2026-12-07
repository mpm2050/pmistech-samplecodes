using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenericDelegates
{
    internal class ActionDelegate
    {
        //Encapsulates a method that has a single parameter and does not return a value.
        static void Display(string name)
        {
            Console.WriteLine("Hello " + name);
        }

      public  static void Caller()
        {
            Console.WriteLine("ActionDelegate");

            Action<string> action = Display;

            action("John");
        }
    }
}
