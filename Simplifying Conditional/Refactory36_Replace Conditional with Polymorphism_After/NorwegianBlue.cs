using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Refactory36_Replace_Conditional_with_Polymorphism_After
{
    public class NorwegianBlue : Bird
    {
        private double voltage;
        private bool isNailed;

        public NorwegianBlue(double voltage, bool isNailed)
        {
            this.voltage = voltage;
            this.isNailed = isNailed;
        }

        public override double GetSpeed()
        {
            return isNailed ? 0 : GetBaseSpeed() + voltage * 0.5;
        }
    }
}
