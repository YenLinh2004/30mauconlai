using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DPM225490_NguyenThiHuynhTran_Refactory33_Consolidate_Conditional_Expression
{
    internal class Program
    {
        static void Main()
        {
            Employee e1 = new Employee(1, 5, false);
            Employee e2 = new Employee(3, 8, true);
            Employee e3 = new Employee(4, 6, false);

            Console.WriteLine($"Nhân viên 1: {e1.DisabilityAmount()}");
            Console.WriteLine($"Nhân viên 2: {e2.DisabilityAmount()}");
            Console.WriteLine($"Nhân viên 3: {e3.DisabilityAmount()}");
        }
    }
}
