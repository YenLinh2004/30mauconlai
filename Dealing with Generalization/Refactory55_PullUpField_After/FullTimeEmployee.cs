using System;

namespace Refactory_65PullUpField_After
{
    class FullTimeEmployee : Employee
    {
        public FullTimeEmployee(string name, double baseSalary)
            : base(name, baseSalary)
        {
        }

        public void ShowInfo()
        {
            Console.WriteLine($"Nhân viên toàn thời gian: {Name}, Lương: {BaseSalary}");
        }
    }
}
