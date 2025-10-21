using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Refactory43_RenameMethod_Before
{
    public class Employee
    {
        public string Name { get; set; }
        public double Salary { get; set; }

        // Tên phương thức không rõ nghĩa
        public double GetData()
        {
            return Salary * 12;
        }
    }
}
