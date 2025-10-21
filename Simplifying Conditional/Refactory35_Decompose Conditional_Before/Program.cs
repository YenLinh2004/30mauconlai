using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Refactory35_Decompose_Conditional
{
    internal class Program
    {
        static void Main()
        {
            Billing bill = new Billing();

            Console.WriteLine("Hóa đơn tháng 7: " + bill.CalculateCharge(new DateTime(2025, 7, 15), 100));
            Console.WriteLine("Hóa đơn tháng 12: " + bill.CalculateCharge(new DateTime(2025, 12, 10), 100));
        }
    }
}
