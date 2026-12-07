using System.ComponentModel;
using System.Numerics;

namespace MulticastingDelegate
{
    internal class Program
    {
        delegate void Operation(int x, int y);

        static void Add(int x, int y) { Console.WriteLine("Add" + x + y); }
        static void Subtract(int x, int y) { Console.WriteLine("Subtract" + (x - y)); }
        static void Multiply(int x, int y) { Console.WriteLine("Multiply" + x * y); }
        static void Divide(int x, int y) { Console.WriteLine("Divide" + x % y); }
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            Operation objOperation = new Operation(Add);
            objOperation += new Operation(Subtract);
            objOperation += new Operation(Multiply);
            objOperation += new Operation(Divide);

            objOperation(3, 5);

            Console.ReadKey();
        }
    }
}
