namespace csharp_dot_net_p1_0009_v4
{
    /// <summary>
    /// Generic Delegates With Parameters
    /// </summary>
    internal class Program
    {
       
        static Func<
            int,//input argument
            int//Last element should be return type
            > square = delegate (int x)
         {
             int xSquare = x * x;
             Console.WriteLine($"{x} square is {xSquare}");

             return xSquare;
         };
        static Func<int, int> squareV2 =  (int x) =>
         {
             int xSquare = x * x;
             Console.WriteLine($"{x} square is {xSquare}");
             return xSquare;
         };


        static Action<int> squareAction = delegate (int x)
        {
            int xSquare = x * x;
            Console.WriteLine($"{x} square is {xSquare}");
        };
        static Predicate<int> equalCheck = delegate (int x,int y)
        {
            Console.WriteLine($"{x} square is {xSquare}");
            return x == y;
        };

        static void Main(string[] args)
        {
          int output =  square(2);

            Console.WriteLine($"Hello, World! output {output}");
          int outputV2 =  squareV2(4);

            Console.WriteLine($"Hello, World! output {outputV2}");

            squareAction(16);


        }
    }
}
