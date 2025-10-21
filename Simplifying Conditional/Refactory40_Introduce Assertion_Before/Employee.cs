using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Refactory40_Introduce_Assertion_Before
{
    public class Employee
    {
        public string Name { get; set; }
        public double Salary { get; set; }

        public void IncreaseSalary(double percent)
        {
            if (percent > 0)
            {
                Salary += Salary * percent / 100;
            }

            // Không có kiểm tra gì thêm,
            // giả định rằng lương luôn > 0.
        }
    }
}
