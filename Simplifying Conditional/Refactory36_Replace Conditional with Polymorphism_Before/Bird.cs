using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Refactory36_Replace_Conditional_with_Polymorphism_Before
{
    public enum BirdType
    {
        European,
        African,
        NorwegianBlue
    }
    public class Bird
    {
        private BirdType type;
        private int numberOfCoconuts;
        private double voltage;
        private bool isNailed;

        public Bird(BirdType type, int numberOfCoconuts = 0, double voltage = 0, bool isNailed = false)
        {
            this.type = type;
            this.numberOfCoconuts = numberOfCoconuts;
            this.voltage = voltage;
            this.isNailed = isNailed;
        }

        public double GetBaseSpeed() => 10.0;
        public double GetLoadFactor() => 1.5;

        public double GetSpeed()
        {
            switch (type)
            {
                case BirdType.European:
                    return GetBaseSpeed();
                case BirdType.African:
                    return GetBaseSpeed() - GetLoadFactor() * numberOfCoconuts;
                case BirdType.NorwegianBlue:
                    return isNailed ? 0 : GetBaseSpeed() + voltage * 0.5;
                default:
                    throw new Exception("Unknown bird type");
            }
        }
    }
}
