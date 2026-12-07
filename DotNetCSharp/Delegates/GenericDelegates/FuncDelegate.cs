using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenericDelegates
{
    internal class FuncDelegate
    {
        //Encapsulates a method that has two parameters and returns a value of the type
        //     specified by the TResult parameter.
        static int Add(int a, int b)
        {
            return a + b;
        }

    public    static void Caller()
        {
            Console.WriteLine("FucDelegate");

            Func<int, int, int> func = Add;

            int result = func(10, 20);

            Console.WriteLine(result);
        }
    }
}
