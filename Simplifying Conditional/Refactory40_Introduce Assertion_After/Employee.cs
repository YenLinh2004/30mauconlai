using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Refactory40_Introduce_Assertion_After
{

    public class Employee
    {
        public string Name { get; set; }
        public double Salary { get; set; }

        public void IncreaseSalary(double percent)
        {
            // Assertion đảm bảo giá trị hợp lệ
            Debug.Assert(percent >= 0, "Percent must be non-negative!");
            Debug.Assert(Salary > 0, "Salary must always be positive!");

            Salary += Salary * percent / 100;
        }
    }
}
