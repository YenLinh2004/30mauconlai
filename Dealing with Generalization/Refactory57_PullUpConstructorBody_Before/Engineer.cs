using System;

namespace Refactory_63PullUpConstructorBody_Before
{
    class Engineer
    {
        private string Name;
        private double BaseSalary;

        public Engineer(string name, double baseSalary)
        {
            // ❌ Trùng lặp với Salesman
            Name = name;
            BaseSalary = baseSalary;
            Console.WriteLine("Khởi tạo kỹ sư...");
        }

        public void PrintInfo()
        {
            Console.WriteLine($"Kỹ sư: {Name}, Lương cơ bản: {BaseSalary}");
        }
    }
}
