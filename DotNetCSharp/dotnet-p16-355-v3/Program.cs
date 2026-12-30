using dotnet_p16_355;
using v1= dotnet_p16_355;
using v2 = dotnet_p16_355_v2;

namespace dotnet_p16_355_v3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World! from dotnet-p16-355-v3");

            string[] args2 = { "Hi", "All" };
            v1.ProgramV1.Main1(args2);

            string[] args3 = { "Hi", "All" };
            v2.ProgramV2.Main2(args3);

        }
    }
}
