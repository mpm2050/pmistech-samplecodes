namespace oops_p1_0013
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Example_Assembly1 objExample = new Example_Assembly1();
            //objExample.privateVar = 10;//Outside of own class Not accessible
            objExample.publicVar = 20;
            //objExample.protectedVar = 30;//Outside of own class Not accessible; Within ame class + derived classes accessible
            objExample.InternalVar = string.Empty;
            objExample.ProtectedInternalVar = string.Empty;

            DerivedExample_Assembly1 objDerivedExample = new DerivedExample_Assembly1();
            //objDerivedExample.privateVar = 10;//Outside of own class Not accessible
            objDerivedExample.publicVar = 20;
            //objDerivedExample.protectedVar = 30;//Outside of derived class Not accessible; Within ame class + derived classes accessible
            objDerivedExample.InternalVar = string.Empty;
            objDerivedExample.ProtectedInternalVar = string.Empty;


            Console.WriteLine("Hello, World!");
        }
    }
}
