namespace DelegateCallback
{
    internal class Program
    {

        public delegate void Del(string message);

        // Create a method for delegate
        public static void DelegateMethod(string message)
        {
            Console.WriteLine(message);
        }

        public static void DelegateWithCallback(int param1, int param2, Del callBack)
        {
            callBack("This is addition " + (param1 + param2).ToString());
        }

        static void Main(string[] args)
        {
            // Instantiate the delegate
            Del handler = DelegateMethod;

            // Call the method with callback
            DelegateWithCallback(2, 56, handler);

            Console.Read();
        }

    }
}
