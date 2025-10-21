using System;

namespace Refactory_64PullUpMethod_After
{
    class Engineer : Employee
    {
        public Engineer(string name, double baseSalary) : base(name, baseSalary)
        {
        }

        public override void PrintInfo()
        {
            Console.WriteLine($"Kỹ sư: {Name}, Lương cơ bản: {BaseSalary}");
        }
    }
}
