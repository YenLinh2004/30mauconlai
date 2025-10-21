using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Refactory36_Replace_Conditional_with_Polymorphism_After
{
    public class African : Bird
    {
        private int numberOfCoconuts;

        public African(int numberOfCoconuts)
        {
            this.numberOfCoconuts = numberOfCoconuts;
        }

        public override double GetSpeed()
        {
            return GetBaseSpeed() - GetLoadFactor() * numberOfCoconuts;
        }
    }
}
