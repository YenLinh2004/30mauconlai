using System;

namespace Refactory_65PullUpField_Before
{
    class FullTimeEmployee
    {
        // ❌ Trùng với PartTimeEmployee
        protected string Name;
        protected double BaseSalary;

        public FullTimeEmployee(string name, double baseSalary)
        {
            Name = name;
            BaseSalary = baseSalary;
        }

        public void ShowInfo()
        {
            Console.WriteLine($"Nhân viên toàn thời gian: {Name}, Lương: {BaseSalary}");
        }
    }
}
