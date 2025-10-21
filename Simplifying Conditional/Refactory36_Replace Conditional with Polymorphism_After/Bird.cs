using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Refactory36_Replace_Conditional_with_Polymorphism_After
{
    public abstract class Bird
    {
        public double GetBaseSpeed() => 10.0;
        public double GetLoadFactor() => 1.5;

        public abstract double GetSpeed();
    }
}
