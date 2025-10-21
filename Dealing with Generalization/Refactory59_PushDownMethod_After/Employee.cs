using System;

namespace Refactory_61PushDownMethod_After
{
    // Sau khi refactor:
    // Đẩy phương thức CalculateSalesBonus xuống lớp con phù hợp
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
    }
}
