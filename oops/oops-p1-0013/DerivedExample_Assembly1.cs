namespace oops_p1_0013
{
    class DerivedExample_Assembly1 : Example_Assembly1
    {
        void accessFromDerivedClassMethod()
        {
            //privateVar = 10;//Not accessible
            publicVar = 20;
            protectedVar = 30;
            InternalVar = string.Empty;
            ProtectedInternalVar = string.Empty;
        }
    }
}
