using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Refactory38_Replace_Nested_Conditional_with_Guard_Clauses_After
{
    public class Employee
    {
        public bool IsDead { get; set; }
        public bool IsSeparated { get; set; }
        public bool IsRetired { get; set; }

        public double GetPayAmount()
        {
            if (IsDead)
                return DeadAmount();

            if (IsSeparated)
                return SeparatedAmount();

            if (IsRetired)
                return RetiredAmount();

            return NormalPayAmount();
        }

        private double DeadAmount() => 0;
        private double SeparatedAmount() => 1000;
        private double RetiredAmount() => 1500;
        private double NormalPayAmount() => 2000;
    }
}
