using System;

namespace Refactory_61PushDownMethod_Before
{
    // Trước khi refactor:
    // Lớp cha có phương thức chỉ dùng cho lớp con (Salesman)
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
        }

        // ❌ Phương thức này chỉ áp dụng cho Salesman, 
        // nhưng lại nằm trong lớp cha => không hợp lý
        public void CalculateSalesBonus()
        {
            Console.WriteLine("Tính hoa hồng bán hàng cho nhân viên.");
        }
    }
}
