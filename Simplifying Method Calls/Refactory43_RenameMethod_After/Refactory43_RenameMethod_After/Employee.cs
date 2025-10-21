using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Refactory43_RenameMethod_After
{
    class Employee
    {
        public string Name { get; set; }
        public double Salary { get; set; }

        // Đổi tên rõ ràng hơn
        public double CalculateAnnualSalary()
        {
            return Salary * 12;
        }
    }
}
