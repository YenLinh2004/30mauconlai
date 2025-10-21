using System;

namespace Refactory_63PullUpConstructorBody_After
{
    class Engineer : Employee
    {
        public Engineer(string name, double baseSalary) : base(name, baseSalary)
        {
            // Không cần khởi tạo lại Name/BaseSalary
            Console.WriteLine(" -> Là kỹ sư.");
        }

        public override void PrintInfo()
        {
            Console.WriteLine($"Kỹ sư: {Name}, Lương cơ bản: {BaseSalary}");
        }
    }
}
