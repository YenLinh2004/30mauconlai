using System;

namespace Refactory_65PullUpField_After
{
    class PartTimeEmployee : Employee
    {
        public PartTimeEmployee(string name, double baseSalary)
            : base(name, baseSalary)
        {
        }

        public void ShowInfo()
        {
            Console.WriteLine($"Nhân viên bán thời gian: {Name}, Lương: {BaseSalary}");
        }
    }
}
