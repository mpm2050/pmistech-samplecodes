namespace csharp_dot_net_p1_0009_v3
{
    /// <summary>
    /// Delegates With Parameters
    /// </summary>
    internal class Program
    {
        static void AddIntegers(int a, int b)
        {
            int c = a + b;
            Console.WriteLine($"Addition {a} + {b} = {c}");
        }

        delegate void CalculatorOperations(int a, int b);
        static CalculatorOperations objAddition = AddIntegers;
        static CalculatorOperations objSubstraction = delegate (int a, int b) //Anoumous methods
         {
             int c = (a - b);
             Console.WriteLine($"Subtraction {a} - {b} = {c}");
         };

        static CalculatorOperations objSubstractionUsingLambdaExpression = 
            (int a, int b) => // => means delegate operator; no need to define after =
        {
            int c = (a - b);
            Console.WriteLine($"Subtraction {a} - {b} = {c}");
        };
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            objAddition(2, 5);  //With delagate method declaration
            objSubstraction(5, 2);  //Without delagate method declaration
            objSubstractionUsingLambdaExpression(5, 2);  //Without delagate method declaration
        }
    }
}
