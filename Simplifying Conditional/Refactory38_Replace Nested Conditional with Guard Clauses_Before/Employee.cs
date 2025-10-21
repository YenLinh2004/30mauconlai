using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Refactory38_Replace_Nested_Conditional_with_Guard_Clauses_Before
{
    public class Employee
    {
        public bool IsDead { get; set; }
        public bool IsSeparated { get; set; }
        public bool IsRetired { get; set; }

        public double GetPayAmount()
        {
            double result;

            if (IsDead)
            {
                result = DeadAmount();
            }
            else
            {
                if (IsSeparated)
                {
                    result = SeparatedAmount();
                }
                else
                {
                    if (IsRetired)
                    {
                        result = RetiredAmount();
                    }
                    else
                    {
                        result = NormalPayAmount();
                    }
                }
            }

            return result;
        }

        private double DeadAmount() => 0;
        private double SeparatedAmount() => 1000;
        private double RetiredAmount() => 1500;
        private double NormalPayAmount() => 2000;
    }

}
