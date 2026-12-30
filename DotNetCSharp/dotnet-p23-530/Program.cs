

namespace dotnet_p23_530
{
    internal class Program
    {

        static int[] ArrInt;
        static string[] ArrString;
        static MyUDT[] ArrMyUDT;
        static object[] ArrObject;

        static void Main(string[] args)
        {
            AssignIntArr(2000);
            Console.WriteLine("Hello, World!");
        }

        private static void AssignIntArr(int ItemCount)
        {
            if (ItemCount >= 2000)
            {
                RedimPreserveInt(ref ArrInt, ItemCount);
            }
            for (int i = 0; i < ItemCount; i++)
            {
                ArrInt[0] = i;
                Console.WriteLine($"{i} added to ArrInt at index: {i}");
            }
        }

        private static void RedimPreserveInt(ref int[] arrInt, int itemCount)
        {
            int[] temp = new int[itemCount];
            if (arrInt != null)
            {
                Array.Copy(arrInt, temp, Math.Min(arrInt.Length, temp.Length));
            }
            arrInt = temp;
        }

        static void AssignIntArr()
        {
            for (int i = 0; i < ArrInt.Length; i++)
            {
                ArrInt[0] = i;
                Console.WriteLine($"{i} added to ArrInt at index: {i}");
            }
        }
    }


    internal class MyUDT
    {
    }
}
