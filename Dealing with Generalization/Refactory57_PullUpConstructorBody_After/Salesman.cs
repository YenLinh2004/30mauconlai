using System;

namespace Refactory_63PullUpConstructorBody_After
{
    class Salesman : Employee
    {
        public Salesman(string name, double baseSalary) : base(name, baseSalary)
        {
            // Không cần lặp lại phần khởi tạo Name/BaseSalary nữa
            Console.WriteLine(" -> Là nhân viên kinh doanh.");
        }

        public override void PrintInfo()
        {
            Console.WriteLine($"Nhân viên kinh doanh: {Name}, Lương cơ bản: {BaseSalary}");
        }
    }
}
