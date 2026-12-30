namespace dotnet_p16_355_v5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            using (DatabaseConnection objDatabaseConnection = new DatabaseConnection())
            {
                Console.WriteLine("using block Enter");

                objDatabaseConnection.DoActions();
                Console.WriteLine("using block Exit");
            }

        }
    }

    internal class DatabaseConnection : IDisposable
    {
        public DatabaseConnection()
        {
            Console.WriteLine("Connection Initialized.");
        }
        public void DoActions()
        {
            Console.WriteLine("Connection Do Actions.");
        }

        public void Dispose()
        {
            Console.WriteLine("Connection released.");
        }
    }
}
