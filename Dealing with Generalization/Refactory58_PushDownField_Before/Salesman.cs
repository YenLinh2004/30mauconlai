using System;

namespace Refactory_62PushDownField_Before
{
    class Salesman : Employee
    {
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
