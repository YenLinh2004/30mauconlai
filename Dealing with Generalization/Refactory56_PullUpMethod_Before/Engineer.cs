using System;

namespace Refactory_64PullUpMethod_Before
{
    class Engineer
    {
        private string Name;
        private double BaseSalary;

        public Engineer(string name, double baseSalary)
        {
            Name = name;
            BaseSalary = baseSalary;
        }

        public void PrintInfo()
        {
            Console.WriteLine($"Kỹ sư: {Name}, Lương cơ bản: {BaseSalary}");
        }

        // ❌ Trùng logic với Salesman
        public void CalculateAnnualBonus()
        {
            double bonus = BaseSalary * 0.1;
            Console.WriteLine($"Thưởng cuối năm cho {Name}: {bonus}");
        }
    }
}
