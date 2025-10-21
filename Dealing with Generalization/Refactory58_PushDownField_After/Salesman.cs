using System;

namespace Refactory_62PushDownField_After
{
    class Salesman : Employee
    {
        // ✅ Field được “push down” từ lớp cha xuống lớp con
        private double SalesTarget = 100.0;

        public Salesman(string name) : base(name)
        {
        }

        public override void PrintInfo()
        {
            Console.WriteLine($"Tên nhân viên kinh doanh: {Name}");
            Console.WriteLine($"Chỉ tiêu doanh số: {SalesTarget} sản phẩm/tháng");
        }
    }
}
