using System;

namespace Refactory_62PushDownField_Before
{
    // Trước khi refactor:
    // Lớp cha chứa field chỉ áp dụng cho lớp con
    class Employee
    {
        protected string Name;
        protected double SalesTarget = 100.0; // ❌ chỉ dùng cho Salesman

        public Employee(string name)
        {
            Name = name;
        }

        public virtual void PrintInfo()
        {
            Console.WriteLine($"Tên nhân viên: {Name}");
            Console.WriteLine($"Chỉ tiêu doanh số: {SalesTarget} sản phẩm (không phù hợp cho tất cả nhân viên)");
        }
    }
}
