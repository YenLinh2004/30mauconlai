using System;

namespace Refactory_64PullUpMethod_After
{
    // ✅ Tạo lớp cha chứa phương thức trùng nhau
    class Employee
    {
        protected string Name;
        protected double BaseSalary;

        public Employee(string name, double baseSalary)
        {
            Name = name;
            BaseSalary = baseSalary;
        }

        public virtual void PrintInfo()
        {
            Console.WriteLine($"Nhân viên: {Name}, Lương cơ bản: {BaseSalary}");
        }

        // ✅ Phương thức được "pull up" từ các lớp con
        public void CalculateAnnualBonus()
        {
            double bonus = BaseSalary * 0.1;
            Console.WriteLine($"Thưởng cuối năm cho {Name}: {bonus}");
        }
    }
}
