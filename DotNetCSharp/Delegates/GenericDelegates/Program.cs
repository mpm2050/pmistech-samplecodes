namespace GenericDelegates
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ActionDelegate.Caller();
            FuncDelegate.Caller();
            PredicateDelegate.Caller();

            Console.WriteLine("Hello, World!");
        }
    }
}
