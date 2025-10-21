using System;

namespace Refactory_63PullUpConstructorBody_Before
{
    class Salesman
    {
        private string Name;
        private double BaseSalary;

        public Salesman(string name, double baseSalary)
        {
            // ❌ Các lớp con đều có logic khởi tạo giống nhau
            Name = name;
            BaseSalary = baseSalary;
            Console.WriteLine("Khởi tạo nhân viên kinh doanh...");
        }

        public void PrintInfo()
        {
            Console.WriteLine($"Nhân viên kinh doanh: {Name}, Lương cơ bản: {BaseSalary}");
        }
    }
}
