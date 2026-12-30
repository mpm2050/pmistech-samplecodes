using oops_p1_0013;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace oops_p1_0013_v2
{
    class DerivedExample_Assembly2 : Example_Assembly1
    {
        void accessFromDerivedClassMethod()
        {
            //privateVar = 10;//Not accessible
            publicVar = 20;
            protectedVar = 30;//Accessible derived class with different assembly
            //InternalVar = string.Empty;//Not accessible
            ProtectedInternalVar = string.Empty;
        }
    }
}
