using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Refactory39_Introduce_Null_Object_After
{
    public sealed class NullCustomer : Customer
    {
        public override bool IsNull => true;

        public override Plan GetPlan()
        {
            return new NullPlan();
        }
    }
}
