using System;

namespace Refactory_61PushDownMethod_After
{
    class Salesman : Employee
    {
        public Salesman(string name) : base(name)
        {
        }

        public override void PrintInfo()
        {
            Console.WriteLine($"Tên nhân viên kinh doanh: {Name}");
            CalculateSalesBonus();
        }

        // ✅ Phương thức được “push down” xuống lớp con
        public void CalculateSalesBonus()
        {
            Console.WriteLine("Tính hoa hồng bán hàng cho nhân viên kinh doanh.");
        }
    }
}
