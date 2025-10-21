using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Refactory35_Decompose_Conditional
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
            double charge;

            if (date < SUMMER_START || date > SUMMER_END)
            {
                charge = quantity * winterRate + winterServiceCharge;
            }
            else
            {
                charge = quantity * summerRate;
            }

            return charge;
        }
    }
}
