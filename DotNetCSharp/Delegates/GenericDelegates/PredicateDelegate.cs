using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenericDelegates
{
    internal class PredicateDelegate
    {
        static bool IsEven(int number)
        {
            return number % 2 == 0;
        }

      public  static void Caller()
        {
            Console.WriteLine("PredicateDelegate");
            Predicate<int> predicate = IsEven;

            Console.WriteLine(predicate(10));
            Console.WriteLine(predicate(15));
        }
    }
}
