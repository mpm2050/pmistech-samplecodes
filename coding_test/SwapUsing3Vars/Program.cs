namespace SwapUsing3Vars
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            int a = 5;
            int b = 10;
            int c = 0;

            Console.WriteLine($"{a} {b}");
            
            c = a;
            a = b;
            b = c;

            Console.WriteLine($"{a} {b}");
        }
    }
}
