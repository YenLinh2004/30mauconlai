using System;

namespace Refactory_64PullUpMethod_After
{
    class Salesman : Employee
    {
        public Salesman(string name, double baseSalary) : base(name, baseSalary)
        {
        }

        public override void PrintInfo()
        {
            Console.WriteLine($"Nhân viên kinh doanh: {Name}, Lương cơ bản: {BaseSalary}");
        }
    }
}
