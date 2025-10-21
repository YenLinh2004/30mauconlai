using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Refactory39_Introduce_Null_Object_Before
{
    public class Customer
    {
        public virtual bool IsNull => false;

        public virtual Plan GetPlan()
        {
            return new Plan { Name = "Premium Plan" };
        }
    }
}
