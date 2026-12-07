namespace SimpleDelegate
{
    internal class Program
    {
        delegate int Add(int x1, int y1);

        static int AddTwoNumbers(int x, int y) { return x + y; }

        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            // Method 1: Using new keyword
            Add objAdd = new Add(AddTwoNumbers);
            Console.WriteLine(objAdd(2423, 42343));

            // Method 2: Direct assignment (Short form)
            Add objAdd2 = AddTwoNumbers;
            Console.WriteLine(objAdd2(2423, 42343));

            Console.Read();
        }
    }
}
