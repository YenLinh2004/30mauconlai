using System;

namespace Refactory_64PullUpMethod_Before
{
    class Salesman
    {
        private string Name;
        private double BaseSalary;

        public Salesman(string name, double baseSalary)
        {
            Name = name;
            BaseSalary = baseSalary;
        }

        public void PrintInfo()
        {
            Console.WriteLine($"Nhân viên kinh doanh: {Name}, Lương cơ bản: {BaseSalary}");
        }

        // ❌ Phương thức này trùng logic với Engineer
        public void CalculateAnnualBonus()
        {
            double bonus = BaseSalary * 0.1;
            Console.WriteLine($"Thưởng cuối năm cho {Name}: {bonus}");
        }
    }
}
