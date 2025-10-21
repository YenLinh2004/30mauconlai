using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Real35_Decompose_Conditional
{
    public class Billing
    {
        private DateTime SUMMER_START = new DateTime(2025, 6, 1);
        private DateTime SUMMER_END = new DateTime(2025, 8, 31);

        private double summerRate = 0.8;
        private double winterRate = 1.2;
        private double winterServiceCharge = 30.0;

        public double CalculateCharge(DateTime date, double quantity)
        {
            if (IsSummer(date))
            {
                return SummerCharge(quantity);
            }
            else
            {
                return WinterCharge(quantity);
            }
        }

        private bool IsSummer(DateTime date)
        {
            return date >= SUMMER_START && date <= SUMMER_END;
        }

        private double SummerCharge(double quantity)
        {
            return quantity * summerRate;
        }

        private double WinterCharge(double quantity)
        {
            return quantity * winterRate + winterServiceCharge;
        }
    }
}
