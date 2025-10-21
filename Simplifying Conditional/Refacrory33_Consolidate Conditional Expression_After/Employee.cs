using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DPM225490_NguyenThiHuynhTran_Real33_Consolidate_Conditional_Expression
{
    public class Employee
    {
        public int Seniority { get; set; }
        public int MonthsDisabled { get; set; }
        public bool IsPartTime { get; set; }

        public Employee(int seniority, int monthsDisabled, bool isPartTime)
        {
            Seniority = seniority;
            MonthsDisabled = monthsDisabled;
            IsPartTime = isPartTime;
        }

        public double DisabilityAmount()
        {
            if (IsNotEligibleForDisability())
            {
                return 0;
            }

            // Giả sử tính mức trợ cấp
            return 1000.0;
        }

        private bool IsNotEligibleForDisability()
        {
            return (Seniority < 2 || MonthsDisabled > 12 || IsPartTime);
        }
    }
}
