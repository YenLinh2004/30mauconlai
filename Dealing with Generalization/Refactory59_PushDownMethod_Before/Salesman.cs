using System;

namespace Refactory_61PushDownMethod_Before
{
    class Salesman : Employee
    {
        public Salesman(string name) : base(name)
        {
        }

        public override void PrintInfo()
        {
            Console.WriteLine($"Tên nhân viên kinh doanh: {Name}");
            CalculateSalesBonus(); // Gọi phương thức của lớp cha
        }
    }
}
