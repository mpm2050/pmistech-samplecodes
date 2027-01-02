namespace csharp_dot_net_p1_0009
{
    /// <summary>
    /// Delegates A function pointer
    /// </summary>
    internal class Program
    {
        static void Show()
        {
            Console.WriteLine("Hello");
        }
        delegate void Display();
        static void Main(string[] args)
        {

            Display d =   Show;
            d();
        }
    }
}
