using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DPM225490_NguyenThiHuynhTran_Refactory33_Consolidate_Conditional_Expression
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
            if (Seniority < 2)
            {
                return 0;
            }
            if (MonthsDisabled > 12)
            {
                return 0;
            }
            if (IsPartTime)
            {
                return 0;
            }

            // Giả sử tính mức trợ cấp
            return 1000.0;
        }
    }
}