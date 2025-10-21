using System;

namespace Refactory_65PullUpField_Before
{
    class PartTimeEmployee
    {
        // ❌ Trùng với FullTimeEmployee
        protected string Name;
        protected double BaseSalary;

        public PartTimeEmployee(string name, double baseSalary)
        {
            Name = name;
            BaseSalary = baseSalary;
        }

        public void ShowInfo()
        {
            Console.WriteLine($"Nhân viên bán thời gian: {Name}, Lương: {BaseSalary}");
        }
    }
}
