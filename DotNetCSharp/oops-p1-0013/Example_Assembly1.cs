using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oops_p1_0013
{
    public class Example_Assembly1
    {
        private int privateVar = 10;
        public int publicVar = 20;
        protected int protectedVar = 30;
        internal string InternalVar = "Accessible within the same assembly";
        protected internal string ProtectedInternalVar = "Accessible within the same assembly or derived classes";
    }
}
