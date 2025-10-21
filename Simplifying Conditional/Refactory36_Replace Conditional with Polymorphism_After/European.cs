using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Refactory36_Replace_Conditional_with_Polymorphism_After
{
    public class European : Bird
    {
        public override double GetSpeed()
        {
            return GetBaseSpeed();
        }
    }
}
