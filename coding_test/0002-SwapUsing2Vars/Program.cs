namespace _0002_SwapUsing2Vars
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            int a = 5;
            int b = 10;
            Console.WriteLine($"{a} {b}");
            a = a + b;
            b = a - b;
            a = a - b;

            Console.WriteLine($"{a} {b}");
        }
    }
}
