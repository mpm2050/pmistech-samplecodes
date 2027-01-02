namespace csharp_dot_net_p1_0009_v2
{
    /// <summary>
    /// Delegates Without separate outside method declaration
    /// </summary>
    internal class Program
    {
        delegate void Display();
        static void Main(string[] args)
        {
            Display objDisplay = delegate () { 
                Console.WriteLine("Hello, World!");
            };


             objDisplay();


        }
    }
}
