using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExtractSubclass_After
{
    // Sau khi refactor:
    // Lớp Employee chỉ chứa phần logic chung
    class Employee
    {
        protected string Name;

        public Employee(string name)
        {
            Name = name;
        }

        public virtual void PrintInfo()
        {
            Console.WriteLine($"Tên nhân viên: {Name}");
            Console.WriteLine(" -> Là kỹ sư, không có chỉ tiêu doanh số.");
        }
    }
}
