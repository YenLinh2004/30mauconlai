using System;

namespace Refactory_63PullUpConstructorBody_After
{
    // ✅ Tạo lớp cha chứa constructor chung
    class Employee
    {
        protected string Name;
        protected double BaseSalary;

        public Employee(string name, double baseSalary)
        {
            Name = name;
            BaseSalary = baseSalary;
            Console.WriteLine("Khởi tạo nhân viên...");
        }

        public virtual void PrintInfo()
        {
            Console.WriteLine($"Nhân viên: {Name}, Lương cơ bản: {BaseSalary}");
        }
    }
}
