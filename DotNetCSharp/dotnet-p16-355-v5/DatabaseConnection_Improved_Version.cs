namespace dotnet_p16_355_v5
{
    class DatabaseConnection_Improved_Version : IDisposable
    {
        private bool disposedValue;

        public DatabaseConnection_Improved_Version() { }

        protected virtual void Dispose(bool disposing)
        {
            Console.WriteLine("User Defined Dispose(bool disposing) Enter");
            if (!disposedValue)
            {
                if (disposing)
                {
                    // TODO: dispose managed state (managed objects)
                }

                // TODO: free unmanaged resources (unmanaged objects) and override finalizer
                // TODO: set large fields to null
                disposedValue = true;

                Console.WriteLine("Inside Dispose(bool disposing)");
            }
            Console.WriteLine("User Defined Dispose(bool disposing) Enter");
        }

        // // TODO: override finalizer only if 'Dispose(bool disposing)' has code to free unmanaged resources
        // ~EmployeeE()
        // {
        //     // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
        //     Dispose(disposing: false);
        // }

        public void Dispose()
        {
            Console.WriteLine("Inside Dispose() Enter");
            // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
            Console.WriteLine("Inside Dispose() Exit");
        }

        internal void DoActions()
        {
            Console.WriteLine("Inside DoActions()");
        }
    }

}
