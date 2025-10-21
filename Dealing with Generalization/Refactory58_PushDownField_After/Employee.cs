using System;

namespace Refactory_62PushDownField_After
{
    // Sau khi refactor:
    // Field SalesTarget được đẩy xuống lớp con vì chỉ áp dụng cho Salesman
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
            Console.WriteLine("Không có chỉ tiêu doanh số (vì không phải nhân viên kinh doanh).");
        }
    }
}
